using SaldoBankTask.Cli;
using SaldoBankTask.Services;
using SaldoBankTask.Storage;

namespace SaldoBankTask.Tests
{
    public class FileStorageTests : IDisposable
    {
        private const string TestFileName = "test_vfs.json";
        private readonly FileStorage _storage;

        public FileStorageTests()
        {
            _storage = new FileStorage(TestFileName);
            if (File.Exists(TestFileName))
            {
                File.Delete(TestFileName);
            }
        }

        public void Dispose()
        {
            if (File.Exists(TestFileName))
            {
                File.Delete(TestFileName);
            }
        }

        [Fact]
        public async void Save_ShouldCreateJsonFile()
        {
            // Arrange
            var vfs = new VirtualFileSystem();
            var service = new FileSystemService(vfs);
            service.CreateFolder("TestFolder");

            // Act
            await _storage.Save(vfs);

            // Assert
            Assert.True(File.Exists(TestFileName));
        }
    }
}
