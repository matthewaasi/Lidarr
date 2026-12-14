using System;
using System.Collections.Generic;
using System.Linq;
using NLog;
using NzbDrone.Common.Cache;
using NzbDrone.Common.Extensions;
using NzbDrone.Common.Serializer;
using NzbDrone.Core.CustomFormats;
using NzbDrone.Core.Download.Aggregation;
using NzbDrone.Core.Download.History;
using NzbDrone.Core.History;
using NzbDrone.Core.Messaging.Events;
using NzbDrone.Core.Music;
using NzbDrone.Core.Music.Events;
using NzbDrone.Core.Parser;
using NzbDrone.Core.Parser.Model;
using NzbDrone.Core.Qualities;

namespace NzbDrone.Core.Download.TrackedDownloads
{
    public interface ITrackedDownloadService
    {
        TrackedDownload Find(string downloadId);
        void StopTracking(string downloadId);
        void StopTracking(List<string> downloadIds);
        TrackedDownload TrackDownload(DownloadClientDefinition downloadClient, DownloadClientItem downloadItem);
        List<TrackedDownload> GetTrackedDownloads();
        void UpdateTrackable(List<TrackedDownload> trackedDownloads);
    }

    public class TrackedDownloadService : ITrackedDownloadService,
                                          IHandle<AlbumInfoRefreshedEvent>,
                                          IHandle<AlbumDeletedEvent>,
                                          IHandle<ArtistAddedEvent>,
                                          IHandle<ArtistsDeletedEvent>
    {
        private readonly IParsingService _parsingService;
        private readonly IHistoryService _historyService;
        private readonly IEventAggregator _eventAggregator;
        private readonly IDownloadHistoryService _downloadHistoryService;
        private readonly IRemoteAlbumAggregationService _aggregationService;
        private readonly ICustomFormatCalculationService _formatCalculator;
        private readonly Logger _logger;
        private readonly ICached<TrackedDownload> _cache;

        public TrackedDownloadService(IParsingService parsingService,
                                      ICacheManager cacheManager,
                                      IHistoryService historyService,
                                      ICustomFormatCalculationService formatCalculator,
                                      IEventAggregator eventAggregator,
                                      IDownloadHistoryService downloadHistoryService,
                                      IRemoteAlbumAggregationService aggregationService,
                                      Logger logger)
        {
            _parsingService = parsingService;
            _historyService = historyService;
            _cache = cacheManager.GetCache<TrackedDownload>(GetType());
            _formatCalculator = formatCalculator;
            _eventAggregator = eventAggregator;
            _downloadHistoryService = downloadHistoryService;
            _aggregationService = aggregationService;
            _logger = logger;
        }

        public TrackedDownload Find(string downloadId)
        {
            return _cache.Find(downloadId);
        }

        private void UpdateCachedItem(TrackedDownload trackedDownload)
        {
            var historyItems = _historyService.FindByDownloadId(trackedDownload.DownloadItem.DownloadId)
                .OrderByDescending(h => h.Date)
                .ToList();

            UpdateRemoteAlbum(trackedDownload, historyItems);
        }

        private void UpdateRemoteAlbum(TrackedDownload trackedDownload, List<EntityHistory> historyItems)
        {
            var grabs = historyItems.Where(h => h.EventType == EntityHistoryEventType.Grabbed).ToList();
            var latestGrab = grabs.FirstOrDefault();

            trackedDownload.Indexer = latestGrab?.Data?.GetValueOrDefault("indexer");
            trackedDownload.Added = latestGrab?.Date;
            trackedDownload.RemoteAlbum = latestGrab == null
                ? MapByTitle(trackedDownload.DownloadItem.Title, historyItems.FirstOrDefault())
                : MapGrabbedAlbum(latestGrab, grabs);

            if (trackedDownload.RemoteAlbum == null)
            {
                return;
            }

            _aggregationService.Augment(trackedDownload.RemoteAlbum);
            trackedDownload.RemoteAlbum.CustomFormats = _formatCalculator.ParseCustomFormat(trackedDownload.RemoteAlbum, trackedDownload.DownloadItem.TotalSize);
        }

        private static RemoteAlbum MapGrabbedAlbum(EntityHistory grab, List<EntityHistory> grabs)
        {
            // A valid client title can still point at a different album than the one requested.
            var albums = grabs.Where(h => h.ArtistId == grab.ArtistId && h.SourceTitle == grab.SourceTitle)
                .Select(h => h.Album)
                .DistinctBy(a => a.Id)
                .ToList();

            var parsed = Parser.Parser.ParseAlbumTitle(grab.SourceTitle) ?? new ParsedAlbumInfo
            {
                ReleaseTitle = grab.SourceTitle,
                ArtistName = grab.Artist.Name,
                AlbumTitle = albums.Count == 1 ? albums[0].Title : null
            };

            parsed.Quality = grab.Quality ?? parsed.Quality ?? new QualityModel();
            parsed.ReleaseGroup = grab.Data?.GetValueOrDefault("releaseGroup") ?? parsed.ReleaseGroup;

            var remoteAlbum = new RemoteAlbum
            {
                Artist = grab.Artist,
                Albums = albums,
                ParsedAlbumInfo = parsed
            };

            if (Enum.TryParse(grab.Data?.GetValueOrDefault("indexerFlags"), true, out IndexerFlags flags))
            {
                remoteAlbum.Release = new ReleaseInfo { IndexerFlags = flags };
            }

            return remoteAlbum;
        }

        private RemoteAlbum MapByTitle(string title, EntityHistory history)
        {
            var parsed = Parser.Parser.ParseAlbumTitle(title);
            var remoteAlbum = parsed == null ? null : _parsingService.Map(parsed);

            if (history == null || (remoteAlbum?.Artist != null && remoteAlbum.Albums.Any()))
            {
                return remoteAlbum;
            }

            parsed = Parser.Parser.ParseAlbumTitle(history.SourceTitle) ??
                     Parser.Parser.ParseAlbumTitleWithSearchCriteria(history.SourceTitle, history.Artist, new List<Album> { history.Album });

            return parsed == null ? remoteAlbum : _parsingService.Map(parsed, history.ArtistId, Array.Empty<int>());
        }

        public void StopTracking(string downloadId)
        {
            var trackedDownload = _cache.Find(downloadId);

            _cache.Remove(downloadId);
            _eventAggregator.PublishEvent(new TrackedDownloadsRemovedEvent(new List<TrackedDownload> { trackedDownload }));
        }

        public void StopTracking(List<string> downloadIds)
        {
            var trackedDownloads = new List<TrackedDownload>();

            foreach (var downloadId in downloadIds)
            {
                var trackedDownload = _cache.Find(downloadId);
                _cache.Remove(downloadId);
                trackedDownloads.Add(trackedDownload);
            }

            _eventAggregator.PublishEvent(new TrackedDownloadsRemovedEvent(trackedDownloads));
        }

        public TrackedDownload TrackDownload(DownloadClientDefinition downloadClient, DownloadClientItem downloadItem)
        {
            var existingItem = Find(downloadItem.DownloadId);

            if (existingItem != null && existingItem.State != TrackedDownloadState.Downloading)
            {
                LogItemChange(existingItem, existingItem.DownloadItem, downloadItem);

                existingItem.DownloadItem = downloadItem;
                existingItem.IsTrackable = true;

                return existingItem;
            }

            var trackedDownload = new TrackedDownload
            {
                DownloadClient = downloadClient.Id,
                DownloadItem = downloadItem,
                Protocol = downloadClient.Protocol,
                IsTrackable = true
            };

            try
            {
                var historyItems = _historyService.FindByDownloadId(downloadItem.DownloadId)
                    .OrderByDescending(h => h.Date)
                    .ToList();

                var downloadHistory = _downloadHistoryService.GetLatestDownloadHistoryItem(downloadItem.DownloadId);

                if (downloadHistory != null)
                {
                    var state = GetStateFromHistory(downloadHistory.EventType);
                    trackedDownload.State = state;

                    if (downloadHistory.EventType == DownloadHistoryEventType.DownloadImportIncomplete)
                    {
                        var messages = Json.Deserialize<List<TrackedDownloadStatusMessage>>(downloadHistory.Data["statusMessages"]).ToArray();
                        trackedDownload.Warn(messages);
                    }
                }

                UpdateRemoteAlbum(trackedDownload, historyItems);

                // Track it so it can be displayed in the queue even though we can't determine which artist it is for
                if (trackedDownload.RemoteAlbum == null)
                {
                    _logger.Trace("No Album found for download '{0}'", trackedDownload.DownloadItem.Title);
                }
            }
            catch (MultipleArtistsFoundException e)
            {
                _logger.Debug(e, "Found multiple artists for " + downloadItem.Title);

                trackedDownload.Warn("Unable to import automatically, found multiple artists: {0}", string.Join(", ", e.Artists));
            }
            catch (Exception e)
            {
                _logger.Debug(e, "Failed to find album for " + downloadItem.Title);

                trackedDownload.Warn("Unable to parse albums from title");
            }

            LogItemChange(trackedDownload, existingItem?.DownloadItem, trackedDownload.DownloadItem);

            _cache.Set(trackedDownload.DownloadItem.DownloadId, trackedDownload);
            return trackedDownload;
        }

        public List<TrackedDownload> GetTrackedDownloads()
        {
            return _cache.Values.ToList();
        }

        public void UpdateTrackable(List<TrackedDownload> trackedDownloads)
        {
            var untrackable = GetTrackedDownloads().ExceptBy(t => t.DownloadItem.DownloadId, trackedDownloads, t => t.DownloadItem.DownloadId, StringComparer.CurrentCulture).ToList();

            foreach (var trackedDownload in untrackable)
            {
                trackedDownload.IsTrackable = false;
            }
        }

        private static TrackedDownloadState GetStateFromHistory(DownloadHistoryEventType eventType)
        {
            switch (eventType)
            {
                case DownloadHistoryEventType.DownloadImportIncomplete:
                    return TrackedDownloadState.ImportFailed;
                case DownloadHistoryEventType.DownloadImported:
                    return TrackedDownloadState.Imported;
                case DownloadHistoryEventType.DownloadFailed:
                    return TrackedDownloadState.DownloadFailed;
                case DownloadHistoryEventType.DownloadIgnored:
                    return TrackedDownloadState.Ignored;
                default:
                    return TrackedDownloadState.Downloading;
            }
        }

        private void LogItemChange(TrackedDownload trackedDownload, DownloadClientItem existingItem, DownloadClientItem downloadItem)
        {
            if (existingItem == null ||
                existingItem.Status != downloadItem.Status ||
                existingItem.CanBeRemoved != downloadItem.CanBeRemoved ||
                existingItem.CanMoveFiles != downloadItem.CanMoveFiles)
            {
                _logger.Debug("Tracking '{0}:{1}': ClientState={2}{3} LidarrStage={4} Album='{5}' OutputPath={6}.",
                    downloadItem.DownloadClientInfo.Name,
                    downloadItem.Title,
                    downloadItem.Status,
                    downloadItem.CanBeRemoved ? "" : downloadItem.CanMoveFiles ? " (busy)" : " (readonly)",
                    trackedDownload.State,
                    trackedDownload.RemoteAlbum?.ParsedAlbumInfo,
                    downloadItem.OutputPath);
            }
        }

        public void Handle(AlbumInfoRefreshedEvent message)
        {
            var needsToUpdate = false;

            foreach (var album in message.Removed)
            {
                var cachedItems = _cache.Values.Where(t =>
                                            t.RemoteAlbum?.Albums != null &&
                                            t.RemoteAlbum.Albums.Any(e => e.Id == album.Id))
                                        .ToList();

                if (cachedItems.Any())
                {
                    needsToUpdate = true;
                }

                cachedItems.ForEach(UpdateCachedItem);
            }

            if (needsToUpdate)
            {
                _eventAggregator.PublishEvent(new TrackedDownloadRefreshedEvent(GetTrackedDownloads()));
            }
        }

        public void Handle(AlbumDeletedEvent message)
        {
            var cachedItems = _cache.Values
                .Where(t =>
                    t.RemoteAlbum?.Albums != null &&
                    t.RemoteAlbum.Albums.Any(a => a.Id == message.Album.Id || a.ForeignAlbumId == message.Album.ForeignAlbumId))
                .ToList();

            if (cachedItems.Any())
            {
                cachedItems.ForEach(UpdateCachedItem);

                _eventAggregator.PublishEvent(new TrackedDownloadRefreshedEvent(GetTrackedDownloads()));
            }
        }

        public void Handle(ArtistAddedEvent message)
        {
            var cachedItems = _cache.Values
                .Where(t =>
                    t.RemoteAlbum?.Artist == null ||
                    message.Artist?.ForeignArtistId == t.RemoteAlbum.Artist.ForeignArtistId)
                .ToList();

            if (cachedItems.Any())
            {
                cachedItems.ForEach(UpdateCachedItem);

                _eventAggregator.PublishEvent(new TrackedDownloadRefreshedEvent(GetTrackedDownloads()));
            }
        }

        public void Handle(ArtistsDeletedEvent message)
        {
            var cachedItems = _cache.Values
                .Where(t =>
                    t.RemoteAlbum?.Artist != null &&
                    message.Artists.Any(a => a.Id == t.RemoteAlbum.Artist.Id || a.ForeignArtistId == t.RemoteAlbum.Artist.ForeignArtistId))
                .ToList();

            if (cachedItems.Any())
            {
                cachedItems.ForEach(UpdateCachedItem);

                _eventAggregator.PublishEvent(new TrackedDownloadRefreshedEvent(GetTrackedDownloads()));
            }
        }
    }
}
