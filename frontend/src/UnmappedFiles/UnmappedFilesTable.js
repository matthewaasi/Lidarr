import PropTypes from 'prop-types';
import React, { Component } from 'react';
import Alert from 'Components/Alert';
import ConfirmModal from 'Components/Modal/ConfirmModal';
import LoadingIndicator from 'Components/Loading/LoadingIndicator';
import PageContent from 'Components/Page/PageContent';
import PageContentBody from 'Components/Page/PageContentBody';
import PageToolbar from 'Components/Page/Toolbar/PageToolbar';
import PageToolbarButton from 'Components/Page/Toolbar/PageToolbarButton';
import PageToolbarSection from 'Components/Page/Toolbar/PageToolbarSection';
import TableOptionsModalWrapper from 'Components/Table/TableOptions/TableOptionsModalWrapper';
import VirtualTable from 'Components/Table/VirtualTable';
import VirtualTableRow from 'Components/Table/VirtualTableRow';
import { align, icons, kinds, sortDirections } from 'Helpers/Props';
import hasDifferentItemsOrOrder from 'Utilities/Object/hasDifferentItemsOrOrder';
import translate from 'Utilities/String/translate';
import getSelectedIds from 'Utilities/Table/getSelectedIds';
import selectAll from 'Utilities/Table/selectAll';
import toggleSelected from 'Utilities/Table/toggleSelected';
import UnmappedFilesTableHeader from './UnmappedFilesTableHeader';
import UnmappedFilesTableRow from './UnmappedFilesTableRow';

class UnmappedFilesTable extends Component {

  //
  // Lifecycle

  constructor(props, context) {
    super(props, context);

    this.scrollerRef = React.createRef();

    this.state = {
      allSelected: false,
      allUnselected: false,
      pendingDelete: null,
      lastToggled: null,
      selectedState: {}
    };
  }

  componentDidMount() {
    this.setSelectedState();
  }

  componentDidUpdate(prevProps) {
    const {
      items,
      sortKey,
      sortDirection,
      isDeleting,
      deleteError
    } = this.props;

    if (sortKey !== prevProps.sortKey ||
      sortDirection !== prevProps.sortDirection ||
      hasDifferentItemsOrOrder(prevProps.items, items)
    ) {
      this.setSelectedState();
    }

    const hasFinishedDeleting = prevProps.isDeleting &&
                                !isDeleting &&
                                !deleteError;

    if (hasFinishedDeleting) {
      this.onSelectAllChange({ value: false });
    }
  }

  getSelectedIds = () => {
    if (this.state.allUnselected) {
      return [];
    }
    return getSelectedIds(this.state.selectedState);
  };

  setSelectedState() {
    const {
      items
    } = this.props;

    const {
      selectedState
    } = this.state;

    const newSelectedState = {};

    items.forEach((file) => {
      const isItemSelected = selectedState[file.id];

      if (isItemSelected) {
        newSelectedState[file.id] = isItemSelected;
      } else {
        newSelectedState[file.id] = false;
      }
    });

    const selectedCount = getSelectedIds(newSelectedState).length;
    const newStateCount = Object.keys(newSelectedState).length;
    let isAllSelected = false;
    let isAllUnselected = false;

    if (selectedCount === 0) {
      isAllUnselected = true;
    } else if (selectedCount === newStateCount) {
      isAllSelected = true;
    }

    this.setState({ selectedState: newSelectedState, allSelected: isAllSelected, allUnselected: isAllUnselected });
  }

  onSelectAllChange = ({ value }) => {
    this.setState(selectAll(this.state.selectedState, value));
  };

  onSelectAllPress = () => {
    this.onSelectAllChange({ value: !this.state.allSelected });
  };

  onSelectedChange = ({ id, value, shiftKey = false }) => {
    this.setState((state) => {
      return toggleSelected(state, this.props.items, id, value, shiftKey);
    });
  };

  onDeleteUnmappedFilesPress = () => {
    const selectedIds = this.getSelectedIds();

    this.setState({ pendingDelete: selectedIds });
  };

  onRetryAutomaticImportPress = () => {
    this.props.onRetryAutomaticImportPress(this.getSelectedIds());
  };

  rowRenderer = ({ key, rowIndex, style }) => {
    const {
      items,
      columns,
      deleteUnmappedFile
    } = this.props;

    const {
      selectedState
    } = this.state;

    const item = items[rowIndex];

    return (
      <VirtualTableRow
        key={key}
        style={style}
      >
        <UnmappedFilesTableRow
          key={item.id}
          columns={columns}
          isSelected={selectedState[item.id]}
          onSelectedChange={this.onSelectedChange}
          deleteUnmappedFile={deleteUnmappedFile}
          {...item}
        />
      </VirtualTableRow>
    );
  };

  render() {

    const {
      isFetching,
      isPopulated,
      isDeleting,
      error,
      items,
      columns,
      sortKey,
      sortDirection,
      onTableOptionChange,
      onSortPress,
      isScanningFolders,
      isRetryingAutomaticImport,
      onAddMissingArtistsPress,
      deleteUnmappedFiles,
      ...otherProps
    } = this.props;

    const {
      allSelected,
      allUnselected,
      selectedState
    } = this.state;

    const { page, pageSize, totalRecords, search, onQueryChange, onRefresh, deleteError } = this.props;
    const { pendingDelete } = this.state;
    const pages = Math.max(1, Math.ceil(totalRecords / pageSize));
    const selectedTrackFileIds = this.getSelectedIds();
    const busy = isFetching || isDeleting || !!error || isScanningFolders;

    return (
      <PageContent title={translate('UnmappedFiles')}>
        <PageToolbar>
          <PageToolbarSection>
            <PageToolbarButton
              label={`Retry Selected (${selectedTrackFileIds.length})`}
              iconName={icons.REFRESH}
              isDisabled={busy || !selectedTrackFileIds.length}
              isSpinning={isRetryingAutomaticImport}
              onPress={this.onRetryAutomaticImportPress}
            />
            <PageToolbarButton
              label="Retry All"
              iconName={icons.REFRESH}
              isDisabled={busy || !totalRecords || !!search}
              onPress={() => this.props.onRetryAutomaticImportPress([])}
            />
            <PageToolbarButton
              label={translate('AddMissing')}
              iconName={icons.ADD_MISSING_ARTISTS}
              isDisabled={busy || !items.length || !!search}
              isSpinning={isScanningFolders && !isRetryingAutomaticImport}
              onPress={onAddMissingArtistsPress}
            />
            <PageToolbarButton
              label={translate('DeleteSelected')}
              iconName={icons.DELETE}
              isDisabled={busy || selectedTrackFileIds.length === 0}
              isSpinning={isDeleting}
              onPress={this.onDeleteUnmappedFilesPress}
            />
          </PageToolbarSection>

          <PageToolbarSection alignContent={align.RIGHT}>
            <TableOptionsModalWrapper
              {...otherProps}
              columns={columns}
              onTableOptionChange={onTableOptionChange}
            >
              <PageToolbarButton
                label={translate('Options')}
                iconName={icons.TABLE}
              />
            </TableOptionsModalWrapper>

          </PageToolbarSection>
        </PageToolbar>

        <ConfirmModal
          isOpen={!!pendingDelete}
          title="Delete unmapped files"
          message={`Delete ${pendingDelete?.length || 0} selected files from disk? This may be permanent.`}
          kind={kinds.DANGER}
          confirmLabel={translate('Delete')}
          onCancel={() => this.setState({ pendingDelete: null })}
          onConfirm={() => {
            this.setState({ pendingDelete: null });
            if (!isDeleting && pendingDelete) {
              deleteUnmappedFiles(pendingDelete);
            }
          }}
        />
        <form style={{ padding: '8px 20px', display: 'flex', gap: 8, flexWrap: 'wrap', alignItems: 'center' }}
          onSubmit={(event) => {
            event.preventDefault();
            onQueryChange({ page: 1, search: event.currentTarget.elements.query.value.trim() });
          }}
        >
          <input name="query" type="search" aria-label="Filter by file path" placeholder="Filter by file path" />
          <button type="submit">Search</button>
          <button type="button" disabled={isFetching} onClick={onRefresh}>Refresh</button>
          <button type="button" disabled={isFetching || page <= 1} onClick={() => onQueryChange({ page: page - 1 })}>Previous</button>
          <span>Page {page} of {pages} · {totalRecords} files</span>
          <button type="button" disabled={isFetching || page >= pages} onClick={() => onQueryChange({ page: page + 1 })}>Next</button>
          <select aria-label="Files per page" value={pageSize} onChange={(event) => onQueryChange({ pageSize: Number(event.target.value), page: 1 })}>
            {[100, 250, 500, 1000].map((size) => <option key={size} value={size}>{size} per page</option>)}
          </select>
        </form>
        {error && <Alert kind={kinds.DANGER}>Unable to load unmapped files ({error.status || error.statusText || 'connection failed'}). {error.responseJSON?.message} <button type="button" onClick={onRefresh}>Retry</button></Alert>}
        {deleteError && <Alert kind={kinds.DANGER}>{deleteError.responseJSON?.message || 'Deletion failed. Refresh and check the remaining files.'}</Alert>}
        <PageContentBody ref={this.scrollerRef} >
          {
            isFetching && !isPopulated &&
              <LoadingIndicator />
          }

          {
            isPopulated && !error && !items.length &&
              <Alert kind={kinds.INFO}>
                {search ? 'No files match this search.' : 'No unmapped files found.'}
              </Alert>
          }

          {
            isPopulated &&
            !!items.length &&
            this.scrollerRef.current ?
              <VirtualTable
                items={items}
                columns={columns}
                scroller={this.scrollerRef.current}
                isSmallScreen={false}
                overscanRowCount={10}
                rowRenderer={this.rowRenderer}
                header={
                  <UnmappedFilesTableHeader
                    columns={columns}
                    sortKey={sortKey}
                    sortDirection={sortDirection}
                    onTableOptionChange={onTableOptionChange}
                    onSortPress={onSortPress}
                    allSelected={allSelected}
                    allUnselected={allUnselected}
                    onSelectAllChange={this.onSelectAllChange}
                  />
                }
                selectedState={selectedState}
                sortKey={sortKey}
                sortDirection={sortDirection}
              /> :
              null
          }
        </PageContentBody>
      </PageContent>
    );
  }
}

UnmappedFilesTable.propTypes = {
  page: PropTypes.number.isRequired,
  pageSize: PropTypes.number.isRequired,
  totalRecords: PropTypes.number.isRequired,
  search: PropTypes.string.isRequired,
  onRefresh: PropTypes.func.isRequired,
  onQueryChange: PropTypes.func.isRequired,
  isFetching: PropTypes.bool.isRequired,
  isPopulated: PropTypes.bool.isRequired,
  isDeleting: PropTypes.bool.isRequired,
  deleteError: PropTypes.object,
  error: PropTypes.object,
  items: PropTypes.arrayOf(PropTypes.object).isRequired,
  columns: PropTypes.arrayOf(PropTypes.object).isRequired,
  sortKey: PropTypes.string,
  sortDirection: PropTypes.oneOf(sortDirections.all),
  onTableOptionChange: PropTypes.func.isRequired,
  onSortPress: PropTypes.func.isRequired,
  deleteUnmappedFile: PropTypes.func.isRequired,
  deleteUnmappedFiles: PropTypes.func.isRequired,
  isScanningFolders: PropTypes.bool.isRequired,
  isRetryingAutomaticImport: PropTypes.bool.isRequired,
  onRetryAutomaticImportPress: PropTypes.func.isRequired,
  onAddMissingArtistsPress: PropTypes.func.isRequired
};

export default UnmappedFilesTable;
