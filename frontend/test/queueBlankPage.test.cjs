const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const vm = require('node:vm');
const { test } = require('node:test');
const babel = require('@babel/core');

function load(file, imports = {}) {
  const filename = path.resolve(__dirname, '../src', file);
  const { code } = babel.transformSync(fs.readFileSync(filename, 'utf8'), {
    filename, babelrc: false, configFile: false,
    presets: [['@babel/preset-env', { targets: { node: 'current' }, modules: 'commonjs' }], '@babel/preset-react']
  });
  const module = { exports: {} };
  vm.runInNewContext(code, { module, exports: module.exports,
    require: (id) => Object.hasOwn(imports, id) ? imports[id] : require(id)
  }, { filename });
  return module.exports;
}

const hasDifferentItems = load('Utilities/Object/hasDifferentItems.js').default;
const selectUniqueIds = load('Utilities/Object/selectUniqueIds.js').default;

const QueueConnector = load('Activity/Queue/QueueConnector.js', {
  'react-redux': { connect: () => (Component) => Component },
  'Components/withCurrentPage': (Component) => Component,
  'Commands/commandNames': { REFRESH_MONITORED_DOWNLOADS: 'RefreshMonitoredDownloads', RETRY_AI_MATCHES: 'RetryAiMatches' },
  'Store/Actions/albumActions': { fetchAlbums: () => {}, clearAlbums: () => {} },
  'Store/Actions/commandActions': { executeCommand: () => {}, executeCommandHelper: () => {} },
  'Store/Actions/queueActions': {},
  'Store/Selectors/createClientSideCollectionSelector': { createCustomFiltersSelector: () => () => [] },
  'Store/Selectors/createCommandExecutingSelector': () => () => false,
  'Utilities/Object/hasDifferentItems': { default: hasDifferentItems },
  'Utilities/Object/selectUniqueIds': { default: selectUniqueIds },
  'Utilities/pagePopulator': { registerPagePopulator: () => {}, unregisterPagePopulator: () => {} },
  './Queue': () => null
}).default;

const albumItems = () => [{ id: 1, albumId: 10 }, { id: 2, albumId: 11 }];

function run(prevProps, nextProps) {
  const calls = [];
  const connector = new QueueConnector({});
  const makeProps = (overrides) => ({
    items: [],
    includeUnknownArtistItems: true,
    isAlbumsPopulated: false,
    isAlbumsFetching: false,
    albumsError: null,
    fetchAlbums: (payload) => calls.push(['fetchAlbums', payload]),
    clearAlbums: () => calls.push(['clearAlbums']),
    repopulate: () => calls.push(['repopulate']),
    ...overrides
  });

  connector.props = makeProps(nextProps);
  connector.componentDidUpdate(makeProps(prevProps));
  return calls;
}

test('restored queue items with unchanged ids still fetch their albums', () => {
  // Simulates a queue fetch that resolved after the page unmounted (which
  // cleared the albums) repopulating the store, then the user returning to
  // the queue page: items are restored with the same ids, so the old code
  // never fetched the albums and the page rendered blank.
  const calls = run({ items: albumItems() }, { items: albumItems() });
  assert.deepEqual(calls, [['fetchAlbums', { albumIds: [10, 11] }]]);
});

test('albums are not fetched again when they are already populated', () => {
  const calls = run(
    { items: albumItems(), isAlbumsPopulated: true },
    { items: albumItems(), isAlbumsPopulated: true }
  );
  assert.deepEqual(calls, []);
});

test('albums are not fetched while a fetch is already in flight', () => {
  const calls = run(
    { items: albumItems(), isAlbumsFetching: true },
    { items: albumItems(), isAlbumsFetching: true }
  );
  assert.deepEqual(calls, []);
});

test('albums are not retried on every render after a failed fetch', () => {
  const calls = run(
    { items: albumItems(), albumsError: { status: 500 } },
    { items: albumItems(), albumsError: { status: 500 } }
  );
  assert.deepEqual(calls, []);
});

test('changed items still fetch the new albums', () => {
  const calls = run({ items: [] }, { items: albumItems() });
  assert.deepEqual(calls, [['fetchAlbums', { albumIds: [10, 11] }]]);
});

test('items becoming empty still clears the albums', () => {
  const calls = run({ items: albumItems() }, { items: [] });
  assert.deepEqual(calls, [['clearAlbums']]);
});

test('queue items without album ids do not trigger album fetches', () => {
  const items = () => [{ id: 1, albumId: null }, { id: 2 }];
  const calls = run({ items: items() }, { items: items() });
  assert.deepEqual(calls, []);
});