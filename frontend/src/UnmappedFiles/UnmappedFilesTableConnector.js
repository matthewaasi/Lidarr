import PropTypes from 'prop-types';
import React, { Component } from 'react';
import { connect } from 'react-redux';
import { createSelector } from 'reselect';
import * as commandNames from 'Commands/commandNames';
import withCurrentPage from 'Components/withCurrentPage';
import { executeCommand } from 'Store/Actions/commandActions';
import { setTrackFilesSort, setTrackFilesTableOption } from 'Store/Actions/trackFileActions';
import createAjaxRequest from 'Utilities/createAjaxRequest';
import createCommandExecutingSelector from 'Store/Selectors/createCommandExecutingSelector';
import createDimensionsSelector from 'Store/Selectors/createDimensionsSelector';
import { registerPagePopulator, unregisterPagePopulator } from 'Utilities/pagePopulator';
import UnmappedFilesTable from './UnmappedFilesTable';

const refreshDelay = 100;

function createMapStateToProps() {
  return createSelector(
    (state) => state.trackFiles,
    createCommandExecutingSelector(commandNames.RESCAN_FOLDERS),
    createCommandExecutingSelector(commandNames.RESCAN_FOLDERS, { filter: 'matched', addNewArtists: false }),
    createDimensionsSelector(),
    (
      trackFiles,
      isScanningFolders,
      isRetryingAutomaticImport,
      dimensionsState
    ) => {
      const { columns, sortKey, sortDirection } = trackFiles;

      return {
        columns,
        sortKey,
        sortDirection,
        isScanningFolders,
        isRetryingAutomaticImport,
        isSmallScreen: dimensionsState.isSmallScreen
      };
    }
  );
}

function createMapDispatchToProps(dispatch, props) {
  return {
    onTableOptionChange(payload) {
      dispatch(setTrackFilesTableOption(payload));
    },

    onSortPress(sortKey) {
      dispatch(setTrackFilesSort({ sortKey }));
    },

    onRetryAutomaticImportPress(trackFileIds) {
      dispatch(executeCommand({
        name: commandNames.RESCAN_FOLDERS,
        filter: 'matched',
        addNewArtists: false,
        trackFileIds
      }));
    },

    onAddMissingArtistsPress() {
      dispatch(executeCommand({
        name: commandNames.RESCAN_FOLDERS,
        filter: 'matched'
      }));
    }
  };
}

class UnmappedFilesTableConnector extends Component {
  //
  // Lifecycle

  state = {
    items: [], page: 1, pageSize: 250, search: '', totalRecords: 0,
    isPopulated: false, isFetching: true, isDeleting: false, error: null, deleteError: null
  };

  componentDidMount() {
    this.mounted = true;
    registerPagePopulator(this.repopulate, ['trackFileUpdated']);

    this.fetchUnmappedFiles();
  }

  componentDidUpdate(prev) {
    if (prev.sortKey !== this.props.sortKey || prev.sortDirection !== this.props.sortDirection) {
      this.changeQuery({ page: 1 });
    } else if (prev.isScanningFolders && !this.props.isScanningFolders) {
      this.repopulate();
    }
  }

  componentWillUnmount() {
    this.mounted = false;
    unregisterPagePopulator(this.repopulate);

    clearTimeout(this.refreshTimer);
    this.refreshTimer = null;
    this.needsRefresh = false;

    const activeRequest = this.activeRequest;
    this.activeRequest = null;
    activeRequest?.abortRequest();
  }

  //
  // Control

  activeRequest = null;
  refreshTimer = null;
  needsRefresh = false;

  repopulate = () => {
    if (this.activeRequest) {
      this.needsRefresh = true;
    } else if (this.refreshTimer === null) {
      this.refreshTimer = setTimeout(() => {
        this.refreshTimer = null;
        this.fetchUnmappedFiles();
      }, refreshDelay);
    }
  };

  fetchUnmappedFiles = () => {
    const { page, pageSize, search } = this.state;
    const { sortKey, sortDirection } = this.props;

    this.setState({ isFetching: true, error: null });
    const activeRequest = createAjaxRequest({
      url: '/trackFile/unmapped',
      timeout: 60000,
      data: { page, pageSize, search, sortKey, descending: sortDirection === 'descending' }
    });
    this.activeRequest = activeRequest;

    activeRequest.request.done(({ records, totalRecords }) => {
      if (this.activeRequest === activeRequest) {
        this.setState({
          items: records,
          totalRecords,
          page: Math.min(page, Math.max(1, Math.ceil(totalRecords / pageSize))),
          isFetching: false,
          isPopulated: true
        });
      }
    });
    activeRequest.request.fail((error) => {
      if (this.activeRequest === activeRequest) {
        this.setState({ error, isFetching: false });
      }
    });
    activeRequest.request.always(() => {
      if (this.activeRequest !== activeRequest) {
        return;
      }

      this.activeRequest = null;

      if (this.needsRefresh) {
        this.needsRefresh = false;
        this.repopulate();
      }
    });
  };

  //
  // Only this page owns the results. Album responses and SignalR cannot replace them.
  changeQuery = (query) => {
    clearTimeout(this.refreshTimer);
    this.refreshTimer = null;
    this.needsRefresh = false;
    const previous = this.activeRequest;
    this.activeRequest = null;
    previous?.abortRequest();
    this.setState({ ...query, items: [], isPopulated: false, isFetching: true }, this.fetchUnmappedFiles);
  };

  deleteFiles = (trackFileIds) => {
    if (this.state.isDeleting || !trackFileIds.length) {
      return;
    }

    this.setState({ isDeleting: true, deleteError: null });
    const { request } = createAjaxRequest({
      url: '/trackFile/unmapped',
      method: 'DELETE',
      dataType: 'json',
      data: JSON.stringify({ trackFileIds })
    });
    request.fail((deleteError) => {
      if (this.mounted) {
        this.setState({ deleteError });
      }
    });
    request.always(() => {
      if (this.mounted) {
        this.setState({ isDeleting: false });
        this.repopulate();
      }
    });
  };

  // Render

  render() {
    return (
      <UnmappedFilesTable
        {...this.props}
        {...this.state}
        onQueryChange={this.changeQuery}
        onRefresh={this.repopulate}
        deleteUnmappedFile={(id) => this.deleteFiles([id])}
        deleteUnmappedFiles={this.deleteFiles}
      />
    );
  }
}

UnmappedFilesTableConnector.propTypes = {
  isSmallScreen: PropTypes.bool.isRequired,
  onSortPress: PropTypes.func.isRequired,
  onTableOptionChange: PropTypes.func.isRequired,
  sortKey: PropTypes.string,
  sortDirection: PropTypes.string,
  isScanningFolders: PropTypes.bool.isRequired
};

export default withCurrentPage(
  connect(createMapStateToProps, createMapDispatchToProps)(UnmappedFilesTableConnector)
);
