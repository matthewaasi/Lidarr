const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const { test } = require('node:test');
const vm = require('node:vm');
const babel = require('@babel/core');

function load(file, imports = {}, globals = {}) {
  const filename = path.resolve(__dirname, '../src', file);
  const { code } = babel.transformSync(fs.readFileSync(filename, 'utf8'), {
    filename,
    babelrc: false,
    configFile: false,
    presets: [['@babel/preset-env', { targets: { node: 'current' }, modules: 'commonjs' }], '@babel/preset-react']
  });
  const module = { exports: {} };
  vm.runInNewContext(code, {
    module,
    exports: module.exports,
    require: (id) => Object.hasOwn(imports, id) ? imports[id] : require(id),
    ...globals
  }, { filename });
  return module.exports;
}

function harness() {
  const timers = new Map();
  let nextTimerId = 0;
  const requests = [];
  const actions = [];
  const populator = load('Utilities/pagePopulator.js');

  const ajax = (options) => {
      const success = [];
      const failure = [];
      const request = {
        options,
        aborted: false,
        done(callback) { success.push(callback); },
        fail(callback) { failure.push(callback); },
        always(callback) { success.push(callback); failure.push(callback); },
        resolve(data = { records: [], totalRecords: 0 }) { success.forEach((callback) => callback(data)); },
        reject(error = { status: 500 }) { failure.forEach((callback) => callback(error)); }
      };
      requests.push(request);
      return { request, abortRequest: () => { request.aborted = true; } };
    };

  const { Connector, mapDispatch } = load('UnmappedFiles/UnmappedFilesTableConnector.js', {
    'react-redux': { connect: (_, mapDispatch) => (Connector) => ({ Connector, mapDispatch }) },
    'Commands/commandNames': {},
    'Components/withCurrentPage': (Connector) => Connector,
    'Store/Actions/commandActions': {},
    'Store/Actions/trackFileActions': {},
    'Utilities/createAjaxRequest': ajax,
    'Store/Selectors/createClientSideCollectionSelector': {},
    'Store/Selectors/createCommandExecutingSelector': {},
    'Store/Selectors/createDimensionsSelector': {},
    'Utilities/pagePopulator': populator,
    './UnmappedFilesTable': () => null
  }, {
    setTimeout(callback) {
      const id = ++nextTimerId;
      timers.set(id, callback);
      return id;
    },
    clearTimeout: (id) => timers.delete(id)
  }).default;

  const connector = new Connector(mapDispatch((action) => actions.push(action)));
  connector.setState = (patch, callback) => {
    actions.push(patch);
    Object.assign(connector.state, patch);
    callback?.();
  };
  connector.componentDidMount();

  return {
    requests,
    connector,
    actions,
    trackFilesUpdated(count) {
      for (let index = 0; index < count; index++) {
        populator.repopulatePage('trackFileUpdated');
      }
    },
    flushTimers() {
      const scheduled = [...timers.values()];
      timers.clear();
      scheduled.forEach((callback) => callback());
    },
    unmount: () => connector.componentWillUnmount()
  };
}

test('updates during the initial request produce one follow-up after it completes', () => {
  const page = harness();
  assert.equal(page.requests.length, 1);
  assert.equal(page.requests[0].options.url, '/trackFile/unmapped');
  assert.equal(page.requests[0].options.data.pageSize, 250);

  page.trackFilesUpdated(100);
  page.flushTimers();
  assert.equal(page.requests.length, 1);

  page.requests[0].resolve();
  page.trackFilesUpdated(10);
  page.flushTimers();
  assert.equal(page.requests.length, 2);

  page.requests[1].resolve();
  page.flushTimers();
  assert.equal(page.requests.length, 2);
  page.unmount();
});

test('idle updates share one fetch, and a failure releases the pending refresh', () => {
  const page = harness();
  page.requests[0].resolve();

  page.trackFilesUpdated(100);
  assert.equal(page.requests.length, 1);
  page.flushTimers();
  assert.equal(page.requests.length, 2);

  page.trackFilesUpdated(100);
  page.requests[1].reject();
  page.flushTimers();
  assert.equal(page.requests.length, 3);

  page.requests[2].reject();
  page.flushTimers();
  assert.equal(page.requests.length, 3);
  page.unmount();
});

test('unmount aborts the request and ignores a late response and queued refresh', () => {
  const page = harness();
  page.trackFilesUpdated(10);
  page.unmount();
  assert.equal(page.requests[0].aborted, true);

  const actionCount = page.actions.length;
  page.requests[0].resolve([{ id: 1 }]);
  page.flushTimers();
  assert.equal(page.actions.length, actionCount);
  assert.equal(page.requests.length, 1);
});

test('unmount cancels a scheduled refresh before it starts', () => {
  const page = harness();
  page.requests[0].resolve();
  page.trackFilesUpdated(10);
  page.unmount();
  page.flushTimers();
  assert.equal(page.requests.length, 1);
});

test('retained album IDs stay visible and refresh failures preserve results', () => {
  const page = harness();
  const records = [{ id: 4, albumId: 22 }];
  page.requests[0].resolve({ records, totalRecords: 1 });
  assert.equal(page.connector.state.items, records);
  page.trackFilesUpdated(1);
  page.flushTimers();
  page.requests[1].reject();
  assert.equal(page.connector.state.error.status, 500);
  assert.equal(page.connector.state.items, records);
  page.connector.repopulate();
  page.flushTimers();
  page.requests[2].resolve();
  assert.equal(page.connector.state.error, null);
  page.unmount();
});

test('changing queries cancels old requests and deletion uses the guarded endpoint', () => {
  const page = harness();
  page.connector.changeQuery({ page: 2, search: 'live' });
  assert.equal(page.requests[0].aborted, true);
  assert.equal(page.requests[1].options.data.page, 2);
  page.requests[0].resolve({ records: [{ id: 99 }], totalRecords: 1 });
  assert.equal(page.connector.state.items.length, 0);
  page.requests[1].resolve();
  page.connector.deleteFiles([42]);
  assert.equal(page.requests[2].options.method, 'DELETE');
  assert.equal(page.requests[2].options.url, '/trackFile/unmapped');
  assert.deepEqual(JSON.parse(page.requests[2].options.data).trackFileIds, [42]);
  page.requests[2].reject({ status: 409 });
  assert.equal(page.connector.state.deleteError.status, 409);
  page.unmount();
});
