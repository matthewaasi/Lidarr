using System.Collections.Generic;
using System.IO.Abstractions;
using FizzWare.NBuilder;
using Moq;
using NUnit.Framework;
using NzbDrone.Common.Disk;
using NzbDrone.Core.Download;
using NzbDrone.Core.Download.TrackedDownloads;
using NzbDrone.Core.MediaFiles;
using NzbDrone.Core.MediaFiles.TrackImport;
using NzbDrone.Core.MediaFiles.TrackImport.Manual;
using NzbDrone.Core.Music;
using NzbDrone.Core.Parser.Model;
using NzbDrone.Core.Test.Framework;
using NzbDrone.Test.Common;

namespace NzbDrone.Core.Test.MediaFiles.TrackImport.Manual
{
    [TestFixture]
    public class ManualImportGrabbedAlbumFixture : CoreTest<ManualImportService>
    {
        private const string DownloadId = "grab-1";
        private TrackedDownload _trackedDownload;
        private IdentificationOverrides _capturedOverrides;

        [SetUp]
        public void Setup()
        {
            Mocker.GetMock<IMakeImportDecision>()
                .Setup(m => m.GetImportDecisions(It.IsAny<List<IFileInfo>>(), It.IsAny<IdentificationOverrides>(), It.IsAny<ImportDecisionMakerInfo>(), It.IsAny<ImportDecisionMakerConfig>()))
                .Callback<List<IFileInfo>, IdentificationOverrides, ImportDecisionMakerInfo, ImportDecisionMakerConfig>((files, overrides, info, config) => _capturedOverrides = overrides)
                .Returns(new List<ImportDecision<LocalTrack>>());

            var downloadItem = Builder<DownloadClientItem>.CreateNew()
                                        .With(h => h.DownloadId = DownloadId)
                                        .With(h => h.Title = "Rufus Wainwright - Heading for Home")
                                        .With(h => h.Status = DownloadItemStatus.Completed)
                                        .Build();

            _trackedDownload = Builder<TrackedDownload>.CreateNew()
                                     .With(c => c.State = TrackedDownloadState.ImportPending)
                                     .With(c => c.DownloadItem = downloadItem)
                                     .With(c => c.ImportItem = downloadItem)
                                     .With(c => c.RemoteAlbum = new RemoteAlbum
                                     {
                                         Artist = new Artist { Id = 7 },
                                         Albums = new List<Album> { new Album { Id = 42, Title = "Heading for Home" } }
                                     })
                                     .Build();

            Mocker.GetMock<ITrackedDownloadService>()
                .Setup(s => s.Find(DownloadId))
                .Returns(_trackedDownload);
        }

        private void GivenAFolder(string folder)
        {
            folder = folder.AsOsAgnostic();
            _trackedDownload.DownloadItem.OutputPath = new OsPath(folder);

            var file = new Mock<IFileInfo>();
            file.SetupGet(f => f.FullName).Returns(folder);

            Mocker.GetMock<IDiskProvider>().Setup(d => d.FolderExists(folder)).Returns(true);
            Mocker.GetMock<IDiskProvider>().Setup(d => d.FileExists(folder)).Returns(false);
            Mocker.GetMock<IDiskScanService>().Setup(d => d.GetAudioFiles(folder, true)).Returns(new[] { file.Object });
        }

        private void GivenAFile(string file)
        {
            file = file.AsOsAgnostic();
            _trackedDownload.DownloadItem.OutputPath = new OsPath(file);

            var fileInfo = new Mock<IFileInfo>();
            fileInfo.SetupGet(f => f.FullName).Returns(file);

            Mocker.GetMock<IDiskProvider>().Setup(d => d.FolderExists(file)).Returns(false);
            Mocker.GetMock<IDiskProvider>().Setup(d => d.FileExists(file)).Returns(true);
            Mocker.GetMock<IDiskProvider>().Setup(d => d.GetFileInfo(file)).Returns(fileInfo.Object);
        }

        [Test]
        public void opening_manual_import_for_a_tracked_folder_prefers_the_grabbed_album()
        {
            const string folder = @"C:\Test\Heading for Home";
            GivenAFolder(folder);

            Subject.GetMediaFiles(folder, DownloadId, null, FilterFilesType.None, false);

            Assert.That(_capturedOverrides, Is.Not.Null);
            Assert.That(_capturedOverrides.Album?.Id, Is.EqualTo(42));
            Assert.That(_capturedOverrides.Artist?.Id, Is.EqualTo(7));
        }

        [Test]
        public void opening_manual_import_for_a_tracked_file_prefers_the_grabbed_album()
        {
            const string file = @"C:\Test\Heading for Home\02 - Heading for Home.flac";
            GivenAFile(file);

            Subject.GetMediaFiles(file, DownloadId, null, FilterFilesType.None, false);

            Assert.That(_capturedOverrides, Is.Not.Null);
            Assert.That(_capturedOverrides.Album?.Id, Is.EqualTo(42));
            Assert.That(_capturedOverrides.Artist?.Id, Is.EqualTo(7));
        }

        [Test]
        public void a_grab_covering_several_albums_falls_back_to_tag_matching()
        {
            _trackedDownload.RemoteAlbum.Albums.Add(new Album { Id = 43, Title = "Folkocracy" });

            const string folder = @"C:\Test\Heading for Home";
            GivenAFolder(folder);

            Subject.GetMediaFiles(folder, DownloadId, null, FilterFilesType.None, false);

            Assert.That(_capturedOverrides, Is.Not.Null);
            Assert.That(_capturedOverrides?.Album, Is.Null);
        }
    }
}
