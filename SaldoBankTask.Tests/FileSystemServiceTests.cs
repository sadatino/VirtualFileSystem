using SaldoBankTask.Cli;
using SaldoBankTask.Services;

namespace SaldoBankTask.Tests
{
    public class FileSystemServiceTests
    {
        [Fact]
        public void CreateFolder_ShouldCreateNewFolder()
        {
            //Arrange
            var folderName = "lalalala";

            var vfs = new Cli.VirtualFileSystem();
            var fileSystemService = new FileSystemService(vfs);

            //Act
            fileSystemService.CreateFolder(folderName);

            //Assert
            Assert.Single(vfs.RootFolder.Children);
            Assert.Equal(folderName, vfs.RootFolder.Children.First().Name);
        }

        [Fact]
        public void CreateFolder_WhenDuplicateName_ShouldNotCreateFolder()
        {
            // Arrange
            var folderName = "babab16!aba";
            var vfs = new VirtualFileSystem();
            var service = new FileSystemService(vfs);
            service.CreateFolder(folderName);

            // Act
            service.CreateFolder(folderName);

            // Assert
            Assert.Single(vfs.RootFolder.Children);
        }
    }
}
