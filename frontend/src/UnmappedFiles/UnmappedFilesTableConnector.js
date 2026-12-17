import _ from 'lodash';
import PropTypes from 'prop-types';
import React, { Component } from 'react';
import { connect } from 'react-redux';
import { createSelector } from 'reselect';
import * as commandNames from 'Commands/commandNames';
import withCurrentPage from 'Components/withCurrentPage';
import { executeCommand } from 'Store/Actions/commandActions';
import { deleteTrackFile, deleteTrackFiles, fetchUnmappedTrackFiles, setTrackFilesSort, setTrackFilesTableOption } from 'Store/Actions/trackFileActions';
import createClientSideCollectionSelector from 'Store/Selectors/createClientSideCollectionSelector';
import createCommandExecutingSelector from 'Store/Selectors/createCommandExecutingSelector';
import createDimensionsSelector from 'Store/Selectors/createDimensionsSelector';
import { registerPagePopulator, unregisterPagePopulator } from 'Utilities/pagePopulator';
import UnmappedFilesTable from './UnmappedFilesTable';

const refreshDelay = 100;

function createMapStateToProps() {
  return createSelector(
    createClientSideCollectionSelector('trackFiles'),
    createCommandExecutingSelector(commandNames.RESCAN_FOLDERS),
    createCommandExecutingSelector(commandNames.RESCAN_FOLDERS, { filter: 'matched', addNewArtists: false }),
    createDimensionsSelector(),
    (
      trackFiles,
      isScanningFolders,
      isRetryingAutomaticImport,
      dimensionsState
    ) => {
      // trackFiles could pick up mapped entries via signalR so filter again here
      const {
        items,
        ...otherProps
      } = trackFiles;

      const unmappedFiles = _.filter(items, { albumId: 0 });

      return {
        items: unmappedFiles,
        ...otherProps,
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

    fetchUnmappedFiles() {
      return dispatch(fetchUnmappedTrackFiles({ unmapped: true }));
    },

    deleteUnmappedFile(id) {
      dispatch(deleteTrackFile({ id }));
    },

    deleteUnmappedFiles(trackFileIds) {
      dispatch(deleteTrackFiles({ trackFileIds }));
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

  componentDidMount() {
    registerPagePopulator(this.repopulate, ['trackFileUpdated']);

    this.fetchUnmappedFiles();
  }

  componentWillUnmount() {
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
    const activeRequest = this.props.fetchUnmappedFiles();
    this.activeRequest = activeRequest;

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
  // Render

  render() {
    return (
      <UnmappedFilesTable
        {...this.props}
      />
    );
  }
}

UnmappedFilesTableConnector.propTypes = {
  isSmallScreen: PropTypes.bool.isRequired,
  onSortPress: PropTypes.func.isRequired,
  onTableOptionChange: PropTypes.func.isRequired,
  fetchUnmappedFiles: PropTypes.func.isRequired,
  deleteUnmappedFile: PropTypes.func.isRequired,
  deleteUnmappedFiles: PropTypes.func.isRequired
};

export default withCurrentPage(
  connect(createMapStateToProps, createMapDispatchToProps)(UnmappedFilesTableConnector)
);
