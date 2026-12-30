using System.Collections.Generic;
using System.IO;
using System.Linq;
using Dapper;
using NzbDrone.Common;
using NzbDrone.Core.Datastore;
using NzbDrone.Core.Messaging.Events;
using NzbDrone.Core.Music;

namespace NzbDrone.Core.MediaFiles
{
    public interface IMediaFileRepository : IBasicRepository<TrackFile>
    {
        List<TrackFile> GetFilesByArtist(int artistId);
        List<TrackFile> GetFilesByAlbum(int albumId);
        List<TrackFile> GetFilesByRelease(int releaseId);
        List<TrackFile> GetUnmappedFiles();
        List<TrackFile> GetUnmappedByIds(List<int> ids);
        (List<TrackFile> Files, int Total) GetUnmappedPage(int page, int pageSize, string sortKey, bool descending, string search, System.Threading.CancellationToken token);
        List<TrackFile> GetFilesWithBasePath(string path);
        List<TrackFile> GetFileWithPath(List<string> paths);
        TrackFile GetFileWithPath(string path);
        void DeleteFilesByAlbum(int albumId);
        void UnlinkFilesByAlbum(int albumId);
    }

    public class MediaFileRepository : BasicRepository<TrackFile>, IMediaFileRepository
    {
        public MediaFileRepository(IMainDatabase database, IEventAggregator eventAggregator)
            : base(database, eventAggregator)
        {
        }

        protected override bool PublishModelEvents => true;

        // always join with all the other good stuff
        // needed more often than not so better to load it all now
        protected override SqlBuilder Builder() => new SqlBuilder(_database.DatabaseType)
            .LeftJoin<TrackFile, Track>((t, x) => t.Id == x.TrackFileId)
            .LeftJoin<TrackFile, Album>((t, a) => t.AlbumId == a.Id)
            .LeftJoin<Album, Artist>((album, artist) => album.ArtistMetadataId == artist.ArtistMetadataId)
            .LeftJoin<Artist, ArtistMetadata>((a, m) => a.ArtistMetadataId == m.Id);

        protected override List<TrackFile> Query(SqlBuilder builder) => Query(_database, builder).ToList();

        public static IEnumerable<TrackFile> Query(IDatabase database, SqlBuilder builder)
        {
            var fileDictionary = new Dictionary<int, TrackFile>();

            _ = database.QueryJoined<TrackFile, Track, Album, Artist, ArtistMetadata>(builder, (file, track, album, artist, metadata) => Map(fileDictionary, file, track, album, artist, metadata));

            return fileDictionary.Values;
        }

        private static TrackFile Map(Dictionary<int, TrackFile> dict, TrackFile file, Track track, Album album, Artist artist, ArtistMetadata metadata)
        {
            if (!dict.TryGetValue(file.Id, out var entry))
            {
                if (artist != null)
                {
                    artist.Metadata = metadata;
                }

                entry = file;
                entry.Tracks = new List<Track>();
                entry.Album = album;
                entry.Artist = artist;
                dict.Add(entry.Id, entry);
            }

            if (track != null)
            {
                entry.Tracks.Value.Add(track);
            }

            return entry;
        }

        public List<TrackFile> GetFilesByArtist(int artistId)
        {
            return Query(Builder().LeftJoin<Track, AlbumRelease>((t, r) => t.AlbumReleaseId == r.Id)
                         .Where<AlbumRelease>(r => r.Monitored == true)
                         .Where<Artist>(a => a.Id == artistId));
        }

        public List<TrackFile> GetFilesByAlbum(int albumId)
        {
            return Query(Builder().LeftJoin<Track, AlbumRelease>((t, r) => t.AlbumReleaseId == r.Id)
                         .Where<AlbumRelease>(r => r.Monitored == true)
                         .Where<TrackFile>(f => f.AlbumId == albumId));
        }

        public (List<TrackFile> Files, int Total) GetUnmappedPage(int page, int pageSize, string sortKey, bool descending, string search, System.Threading.CancellationToken token)
        {
            var column = sortKey switch
            {
                "size" => "Size",
                "dateAdded" => "DateAdded",
                "quality" => "Quality",
                _ => "Path"
            };
            var direction = descending ? "DESC" : "ASC";
            var where = Unmapped;
            if (!string.IsNullOrWhiteSpace(search))
            {
                where += """ AND LOWER(f."Path") LIKE LOWER(@pattern) ESCAPE '!' """;
            }

            var pattern = "%" + search?.Replace("!", "!!").Replace("%", "!%").Replace("_", "!_") + "%";
            using var connection = _database.OpenConnection();
            var total = connection.ExecuteScalar<int>(new CommandDefinition("SELECT COUNT(*) " + where, new { pattern }, cancellationToken: token));
            token.ThrowIfCancellationRequested();
            var offset = System.Math.Min((long)page - 1, System.Math.Max(0, total - 1) / pageSize) * pageSize;
            var sql = $"""
                SELECT f."Id", f."AlbumId", f."Path", f."Size", f."DateAdded", f."Quality"
                {where} ORDER BY f."{column}" {direction}, f."Id" LIMIT @pageSize OFFSET @offset
                """;
            return (connection.Query<TrackFile>(new CommandDefinition(sql, new { pattern, pageSize, offset }, cancellationToken: token)).ToList(), total);
        }

        private const string Unmapped = """
            FROM "TrackFiles" f WHERE NOT EXISTS
            (SELECT 1 FROM "Tracks" t WHERE t."TrackFileId" = f."Id")
            """;

        public List<TrackFile> GetUnmappedByIds(List<int> ids)
        {
            using var connection = _database.OpenConnection();
            var predicate = _database.DatabaseType == DatabaseType.PostgreSQL ? "= ANY(@batch)" : "IN @batch";
            var sql = "SELECT f.* " + Unmapped + " AND f.\"Id\" " + predicate;
            return ids.Distinct().Chunk(500).SelectMany(batch => connection.Query<TrackFile>(sql, new { batch })).ToList();
        }

        public List<TrackFile> GetUnmappedFiles()
        {
            // x.Id == null is converted to SQL, so warning incorrect
#pragma warning disable CS0472
            return _database.Query<TrackFile>(new SqlBuilder(_database.DatabaseType).Select(typeof(TrackFile))
                                              .LeftJoin<TrackFile, Track>((f, t) => f.Id == t.TrackFileId)
                                              .Where<Track>(t => t.Id == null)).ToList();
#pragma warning restore CS0472
        }

        public void DeleteFilesByAlbum(int albumId)
        {
            Delete(x => x.AlbumId == albumId);
        }

        public void UnlinkFilesByAlbum(int albumId)
        {
            var files = Query(x => x.AlbumId == albumId);
            files.ForEach(x => x.AlbumId = 0);
            SetFields(files, f => f.AlbumId);
        }

        public List<TrackFile> GetFilesByRelease(int releaseId)
        {
            return Query(Builder().Where<Track>(x => x.AlbumReleaseId == releaseId));
        }

        public List<TrackFile> GetFilesWithBasePath(string path)
        {
            // ensure path ends with a single trailing path separator to avoid matching partial paths
            var safePath = path.TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
            return _database.Query<TrackFile>(new SqlBuilder(_database.DatabaseType).Where<TrackFile>(x => x.Path.StartsWith(safePath))).ToList();
        }

        public TrackFile GetFileWithPath(string path)
        {
            return Query(x => x.Path == path).SingleOrDefault();
        }

        public List<TrackFile> GetFileWithPath(List<string> paths)
        {
            // use more limited join for speed
            var builder = new SqlBuilder(_database.DatabaseType)
                .LeftJoin<TrackFile, Track>((f, t) => f.Id == t.TrackFileId);

            var dict = new Dictionary<int, TrackFile>();
            _ = _database.QueryJoined<TrackFile, Track>(builder, (file, track) => MapTrack(dict, file, track)).ToList();
            var all = dict.Values.ToList();

            var joined = all.Join(paths, x => x.Path, x => x, (file, path) => file, PathEqualityComparer.Instance).ToList();
            return joined;
        }

        private TrackFile MapTrack(Dictionary<int, TrackFile> dict, TrackFile file, Track track)
        {
            if (!dict.TryGetValue(file.Id, out var entry))
            {
                entry = file;
                entry.Tracks = new List<Track>();
                dict.Add(entry.Id, entry);
            }

            if (track != null)
            {
                entry.Tracks.Value.Add(track);
            }

            return entry;
        }
    }
}
