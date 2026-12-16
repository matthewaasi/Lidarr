using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using NLog;
using NzbDrone.Common.Disk;
using NzbDrone.Common.Instrumentation.Extensions;
using NzbDrone.Core.Configuration;
using NzbDrone.Core.MediaCover;
using NzbDrone.Core.MediaFiles.Commands;
using NzbDrone.Core.MediaFiles.Events;
using NzbDrone.Core.Messaging.Commands;
using NzbDrone.Core.Messaging.Events;
using NzbDrone.Core.Music;
using NzbDrone.Core.Parser;
using NzbDrone.Core.Parser.Model;
using TagLib;

namespace NzbDrone.Core.MediaFiles
{
    public interface IAudioTagService
    {
        ParsedTrackInfo ReadTags(string file);
        void WriteTags(TrackFile trackfile, bool newDownload, bool force = false);
        void SyncTags(List<Track> tracks);
        void RemoveMusicBrainzTags(IEnumerable<Album> album);
        void RemoveMusicBrainzTags(IEnumerable<AlbumRelease> albumRelease);
        void RemoveMusicBrainzTags(IEnumerable<Track> tracks);
        void RemoveMusicBrainzTags(TrackFile trackfile);
        List<RetagTrackFilePreview> GetRetagPreviewsByArtist(int artistId);
        List<RetagTrackFilePreview> GetRetagPreviewsForFiles(List<TrackFile> files, Action<string> skip, CancellationToken cancellationToken = default);
        List<RetagTrackFilePreview> GetRetagPreviewsByAlbum(int artistId);
        void RetagFiles(int artistId, List<int> fileIds, CancellationToken cancellationToken);
    }

    public class AudioTagService : IAudioTagService,
        IExecute<RetagArtistCommand>,
        IExecute<RetagFilesCommand>
    {
        private readonly IConfigService _configService;
        private readonly IMediaFileService _mediaFileService;
        private readonly IDiskProvider _diskProvider;
        private readonly IRootFolderWatchingService _rootFolderWatchingService;
        private readonly IArtistService _artistService;
        private readonly IMapCoversToLocal _mediaCoverService;
        private readonly IEventAggregator _eventAggregator;
        private readonly Logger _logger;
        private readonly object _tagWriteCompletion = new();

        public AudioTagService(IConfigService configService,
                               IMediaFileService mediaFileService,
                               IDiskProvider diskProvider,
                               IRootFolderWatchingService rootFolderWatchingService,
                               IArtistService artistService,
                               IMapCoversToLocal mediaCoverService,
                               IEventAggregator eventAggregator,
                               Logger logger)
        {
            _configService = configService;
            _mediaFileService = mediaFileService;
            _diskProvider = diskProvider;
            _rootFolderWatchingService = rootFolderWatchingService;
            _artistService = artistService;
            _mediaCoverService = mediaCoverService;
            _eventAggregator = eventAggregator;
            _logger = logger;
        }

        public AudioTag ReadAudioTag(string path)
        {
            return new AudioTag(path);
        }

        public ParsedTrackInfo ReadTags(string path)
        {
            return new AudioTag(path);
        }

        public AudioTag GetTrackMetadata(TrackFile trackfile)
        {
            try
            {
                if (trackfile.Tracks?.Value == null || !trackfile.Tracks.Value.Any())
                {
                    throw new InvalidOperationException("Unable to write tags: Track information is missing from the database");
                }

                var track = trackfile.Tracks.Value[0];

                if (track.AlbumRelease?.Value == null)
                {
                    throw new InvalidOperationException("Unable to write tags: Album release information is missing from the database");
                }

                var release = track.AlbumRelease.Value;

                if (release.Album?.Value == null)
                {
                    throw new InvalidOperationException("Unable to write tags: Album information is missing from the database");
                }

                var album = release.Album.Value;

                if (album.Artist?.Value == null)
                {
                    throw new InvalidOperationException("Unable to write tags: Artist information is missing from the database");
                }

                var albumartist = album.Artist.Value;

                if (track.ArtistMetadata?.Value == null)
                {
                    throw new InvalidOperationException("Unable to write tags: Artist metadata is missing from the database");
                }

                var artist = track.ArtistMetadata.Value;

                string imageFile = null;
                long imageSize = 0;

                if (_configService.EmbedCoverArt)
                {
                    var cover = album.Images.FirstOrDefault(x => x.CoverType == MediaCoverTypes.Cover);
                    if (cover != null)
                    {
                        imageFile = _mediaCoverService.GetCoverPath(album.Id, MediaCoverEntity.Album, cover.CoverType, cover.Extension, null);
                        _logger.Trace("Embedding: {0}", imageFile);
                        var fileInfo = _diskProvider.GetFileInfo(imageFile);
                        if (fileInfo.Exists)
                        {
                            imageSize = fileInfo.Length;
                        }
                        else
                        {
                            imageFile = null;
                        }
                    }
                }

                return new AudioTag
                {
                    Title = track.Title,
                    Performers = new[] { artist.Name },
                    AlbumArtists = new[] { albumartist.Name },
                    Track = (uint)track.AbsoluteTrackNumber,
                    TrackCount = (uint)release.Tracks.Value.Count(x => x.MediumNumber == track.MediumNumber),
                    Album = album.Title,
                    Disc = (uint)track.MediumNumber,
                    DiscCount = (uint)release.Media.Count,

                    // We may have omitted media so index in the list isn't the same as medium number
                    Media = release.Media.SingleOrDefault(x => x.Number == track.MediumNumber)?.Format,
                    Date = release.ReleaseDate,
                    Year = (uint)(album.ReleaseDate?.Year ?? 0),
                    OriginalReleaseDate = album.ReleaseDate,
                    OriginalYear = (uint)(album.ReleaseDate?.Year ?? 0),
                    Publisher = release.Label.FirstOrDefault(),
                    Genres = album.Genres.Any() ? album.Genres.ToArray() : artist.Genres.ToArray(),
                    ImageFile = imageFile,
                    ImageSize = imageSize,
                    MusicBrainzReleaseCountry = IsoCountries.Find(release.Country.FirstOrDefault())?.TwoLetterCode,
                    MusicBrainzReleaseStatus = release.Status.ToLower(),
                    MusicBrainzReleaseType = album.AlbumType.ToLower(),
                    MusicBrainzReleaseId = release.ForeignReleaseId,
                    MusicBrainzArtistId = artist.ForeignArtistId,
                    MusicBrainzReleaseArtistId = albumartist.ForeignArtistId,
                    MusicBrainzReleaseGroupId = album.ForeignAlbumId,
                    MusicBrainzTrackId = track.ForeignTrackId,
                    MusicBrainzRecordingId = track.ForeignRecordingId,
                    MusicBrainzAlbumComment = album.Disambiguation,
                };
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Failed to get track metadata for {0}", trackfile.Path);
                throw;
            }
        }

        private void UpdateTrackfileSizeAndModified(TrackFile trackfile, string path)
        {
            // update the saved file size so that the importer doesn't get confused on the next scan
            var fileInfo = _diskProvider.GetFileInfo(path);
            trackfile.Size = fileInfo.Length;
            trackfile.Modified = fileInfo.LastWriteTimeUtc;

            if (trackfile.Id > 0)
            {
                _mediaFileService.Update(trackfile);
            }
        }

        public void RemoveAllTags(string path)
        {
            TagLib.File file = null;
            try
            {
                file = TagLib.File.Create(path);
                file.RemoveTags(TagLib.TagTypes.AllTags);
                file.Save();
            }
            catch (CorruptFileException ex)
            {
                _logger.Warn(ex, $"Tag removal failed for {path}.  File is corrupt");
            }
            catch (Exception ex)
            {
                _logger.ForWarnEvent()
                       .Exception(ex)
                       .Message($"Tag removal failed for {path}")
                       .WriteSentryWarn("Tag removal failed")
                       .Log();
            }
            finally
            {
                file?.Dispose();
            }
        }

        public void RemoveMusicBrainzTags(string path)
        {
            var tags = new AudioTag(path);
            tags.MusicBrainzReleaseCountry = null;
            tags.MusicBrainzReleaseStatus = null;
            tags.MusicBrainzReleaseType = null;
            tags.MusicBrainzReleaseId = null;
            tags.MusicBrainzArtistId = null;
            tags.MusicBrainzReleaseArtistId = null;
            tags.MusicBrainzReleaseGroupId = null;
            tags.MusicBrainzTrackId = null;
            tags.MusicBrainzRecordingId = null;
            tags.MusicBrainzAlbumComment = null;

            _rootFolderWatchingService.ReportFileSystemChangeBeginning(path);
            tags.Write(path);
        }

        public void WriteTags(TrackFile trackfile, bool newDownload, bool force = false)
        {
            if (!force)
            {
                if (_configService.WriteAudioTags == WriteAudioTagsType.No ||
                    (_configService.WriteAudioTags == WriteAudioTagsType.NewFiles && !newDownload))
                {
                    return;
                }
            }

            if (trackfile.Tracks.Value.Count > 1)
            {
                _logger.Debug($"File {trackfile} is linked to multiple tracks. Not writing tags.");
                return;
            }

            var path = trackfile.Path;
            var oldTags = ReadAudioTag(path);
            var newTags = GetTrackMetadata(trackfile);
            var scrubAudioTags = _configService.ScrubAudioTags;

            // We don't overwrite image when new image is null
            if (newTags.ImageFile == null && !scrubAudioTags)
            {
                newTags.ImageSize = oldTags.ImageSize;
            }

            var diff = oldTags.Diff(newTags);

            if (!diff.Any())
            {
                _logger.Debug("No tags update for {0} due to no difference", trackfile);
                return;
            }

            _rootFolderWatchingService.ReportFileSystemChangeBeginning(path);

            if (scrubAudioTags)
            {
                _logger.Debug($"Scrubbing tags for {trackfile}");
                RemoveAllTags(path);
            }

            _logger.Debug($"Writing tags for {trackfile}");

            newTags.Write(path);

            // Repository updates and synchronous notification handlers run one at a time.
            lock (_tagWriteCompletion)
            {
                UpdateTrackfileSizeAndModified(trackfile, path);
                _eventAggregator.PublishEvent(new TrackFileRetaggedEvent(trackfile.Artist.Value, trackfile, diff, scrubAudioTags));
            }
        }

        public void SyncTags(List<Track> tracks)
        {
            if (_configService.WriteAudioTags != WriteAudioTagsType.Sync)
            {
                return;
            }

            // get the tracks to update
            var trackFiles = _mediaFileService.Get(tracks.Where(x => x.TrackFileId > 0).Select(x => x.TrackFileId));

            _logger.Debug($"Syncing audio tags for {trackFiles.Count} files");

            foreach (var file in trackFiles)
            {
                // populate tracks (which should also have release/album/artist set) because
                // not all of the updates will have been committed to the database yet
                file.Tracks = tracks.Where(x => x.TrackFileId == file.Id).ToList();
                WriteTags(file, false);
            }
        }

        public void RemoveMusicBrainzTags(IEnumerable<Album> albums)
        {
            if (_configService.WriteAudioTags < WriteAudioTagsType.AllFiles)
            {
                return;
            }

            foreach (var album in albums)
            {
                var files = _mediaFileService.GetFilesByAlbum(album.Id);
                foreach (var file in files)
                {
                    RemoveMusicBrainzTags(file);
                }
            }
        }

        public void RemoveMusicBrainzTags(IEnumerable<AlbumRelease> releases)
        {
            if (_configService.WriteAudioTags < WriteAudioTagsType.AllFiles)
            {
                return;
            }

            foreach (var release in releases)
            {
                var files = _mediaFileService.GetFilesByRelease(release.Id);
                foreach (var file in files)
                {
                    RemoveMusicBrainzTags(file);
                }
            }
        }

        public void RemoveMusicBrainzTags(IEnumerable<Track> tracks)
        {
            if (_configService.WriteAudioTags < WriteAudioTagsType.AllFiles)
            {
                return;
            }

            var files = _mediaFileService.Get(tracks.Where(x => x.TrackFileId > 0).Select(x => x.TrackFileId));
            foreach (var file in files)
            {
                RemoveMusicBrainzTags(file);
            }
        }

        public void RemoveMusicBrainzTags(TrackFile trackfile)
        {
            if (_configService.WriteAudioTags < WriteAudioTagsType.AllFiles)
            {
                return;
            }

            var path = trackfile.Path;
            _logger.Debug($"Removing MusicBrainz tags for {path}");

            RemoveMusicBrainzTags(path);

            UpdateTrackfileSizeAndModified(trackfile, path);
        }

        public List<RetagTrackFilePreview> GetRetagPreviewsByArtist(int artistId)
        {
            var files = _mediaFileService.GetFilesByArtist(artistId);

            return GetRetagPreviewsForFiles(OrderPreviewFiles(files).ToList(), null);
        }

        public List<RetagTrackFilePreview> GetRetagPreviewsByAlbum(int albumId)
        {
            var files = _mediaFileService.GetFilesByAlbum(albumId);

            return OrderPreviewFiles(files).Select(file => CompareTags(file, out _)).Where(preview => preview != null).ToList();
        }

        public List<RetagTrackFilePreview> GetRetagPreviewsForFiles(List<TrackFile> files, Action<string> skip, CancellationToken cancellationToken = default)
        {
            var previews = new RetagTrackFilePreview[files.Count];
            var skipped = new bool[files.Count];

            Parallel.For(0, files.Count, GetRetagOptions(cancellationToken), index =>
            {
                var file = files[index];
                try
                {
                    previews[index] = CompareTags(file, out skipped[index]);
                }
                catch (Exception ex) when (skip != null)
                {
                    _logger.Warn(ex, "Unable to preview tags for {0}", file.Path);
                    skipped[index] = true;
                }
            });

            // The review key includes the order of both lists.
            for (var index = 0; index < files.Count; index++)
            {
                if (skipped[index])
                {
                    skip?.Invoke($"{files[index].Path} (unable to compare tags)");
                }
            }

            return previews.Where(preview => preview != null).ToList();
        }

        private static IOrderedEnumerable<TrackFile> OrderPreviewFiles(List<TrackFile> files)
        {
            return files.OrderBy(x => x.Album.Value.Title)
                .ThenBy(x => x.Tracks.Value.FirstOrDefault()?.MediumNumber)
                .ThenBy(x => x.Tracks.Value.FirstOrDefault()?.AbsoluteTrackNumber);
        }

        private RetagTrackFilePreview CompareTags(TrackFile file, out bool skipped)
        {
            skipped = false;

            if (!file.Tracks.Value.Any())
            {
                _logger.Warn($"File {file} is not linked to any tracks");
                return null;
            }

            if (file.Tracks.Value.Count > 1)
            {
                _logger.Debug($"File {file} is linked to multiple tracks. Not writing tags.");
                return null;
            }

            var oldTags = ReadAudioTag(file.Path);
            var newTags = GetTrackMetadata(file);

            if (!oldTags.IsValid || !newTags.IsValid)
            {
                skipped = true;
                return null;
            }

            // We don't overwrite image when new image is null
            if (newTags.ImageFile == null && !_configService.ScrubAudioTags)
            {
                newTags.ImageSize = oldTags.ImageSize;
            }

            var diff = oldTags.Diff(newTags);
            return diff.Count == 0 ? null : new RetagTrackFilePreview
            {
                ArtistId = file.Artist.Value.Id,
                AlbumId = file.Album.Value.Id,
                TrackNumbers = file.Tracks.Value.Select(e => e.AbsoluteTrackNumber).ToList(),
                TrackFileId = file.Id,
                Path = file.Path,
                Changes = diff
            };
        }

        private ParallelOptions GetRetagOptions(CancellationToken cancellationToken)
        {
            return new ParallelOptions
            {
                MaxDegreeOfParallelism = Math.Clamp(_configService.RetagWorkers, 1, ConfigService.MaxRetagWorkers),
                CancellationToken = cancellationToken
            };
        }

        private long? GetRetagFileSize(string path)
        {
            try
            {
                using var stream = _diskProvider.OpenReadStream(path);
                return stream.Length;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                _logger.Debug(ex, "Unable to read the size of {0} for parallel retagging", path);
                return null;
            }
        }

        private void RetagTrackFiles(List<TrackFile> files, CancellationToken cancellationToken)
        {
            var options = GetRetagOptions(cancellationToken);

            void RetagGroup(IEnumerable<TrackFile> group)
            {
                foreach (var file in group)
                {
                    // Once a file starts, finish writing its tags and updating its record.
                    cancellationToken.ThrowIfCancellationRequested();
                    WriteTags(file, false, force: true);
                }
            }

            if (options.MaxDegreeOfParallelism == 1 || files.Count < 2)
            {
                RetagGroup(files);
            }
            else
            {
                // Snapshot lengths before writing. Paths to the same file, including hard
                // links, have the same length and must be processed by the same worker.
                var groups = files.ToLookup(file =>
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    return GetRetagFileSize(file.Path);
                });

                if (groups.Contains(null) || groups.Count == 1)
                {
                    RetagGroup(files);
                }
                else
                {
                    Parallel.ForEach(groups, options, RetagGroup);
                }
            }

            cancellationToken.ThrowIfCancellationRequested();
        }

        public void RetagFiles(int artistId, List<int> fileIds, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var artist = _artistService.GetArtist(artistId);
            var trackFiles = _mediaFileService.Get(fileIds);

            _logger.ProgressInfo("Re-tagging {0} files for {1}", trackFiles.Count, artist.Name);
            RetagTrackFiles(trackFiles, cancellationToken);
            _logger.ProgressInfo("Selected track files re-tagged for {0}", artist.Name);
        }

        public void Execute(RetagFilesCommand message)
        {
            RetagFiles(message.ArtistId, message.Files, message.CancellationToken);
        }

        public void Execute(RetagArtistCommand message)
        {
            _logger.Debug("Re-tagging all files for selected artists");
            var artists = _artistService.GetArtists(message.ArtistIds);

            foreach (var artist in artists)
            {
                message.CancellationToken.ThrowIfCancellationRequested();

                var trackFiles = _mediaFileService.GetFilesByArtist(artist.Id);
                _logger.ProgressInfo("Re-tagging all files in artist: {0}", artist.Name);
                RetagTrackFiles(trackFiles, message.CancellationToken);

                _logger.ProgressInfo("All track files re-tagged for {0}", artist.Name);
            }
        }
    }
}
