/* eslint max-params: 0 */
import { connect } from 'react-redux';
import { createSelector } from 'reselect';
import createArtistSelector from 'Store/Selectors/createArtistSelector';
import createTrackFileSelector from 'Store/Selectors/createTrackFileSelector';
import AlbumRow from './AlbumRow';

const purpleBadgeQueueStates = [
  'downloading',
  'importBlocked',
  'importFailed',
  'importPending',
  'importing'
];

function createMapStateToProps() {
  return createSelector(
    createArtistSelector(),
    createTrackFileSelector(),
    (state) => state.queue.details.items,
    (state, ownProps) => ownProps.id,
    (artist = {}, trackFile, queueItems = [], albumId) => {
      const isDownloading = queueItems.some(
        (item) =>
          item.albumId === albumId &&
          (!item.trackedDownloadState || purpleBadgeQueueStates.includes(item.trackedDownloadState))
      );

      return {
        foreignArtistId: artist.foreignArtistId,
        artistMonitored: artist.monitored,
        trackFilePath: trackFile ? trackFile.path : null,
        isDownloading
      };
    }
  );
}
export default connect(createMapStateToProps)(AlbumRow);
