using Moq;
using SaldoBankTask.Services;
using SaldoBankTask.Services.Intefaces;

namespace SaldoBankTask.Tests
{
    public class CommandProcessorTests
    {
        [Fact]
        public void Execute_MkdirCommand_ShouldCallCreateFolder()
        {
            // Arrange
            var mockService = new Mock<IFileSystemService>();
            var processor = new CommandProcessor(mockService.Object);

            // Act
            processor.Execute("mkdir", "TestFolder");

            // Assert
            mockService.Verify(s => s.CreateFolder("TestFolder"), Times.Once);
        }

        [Fact]
        public void Execute_UnknownCommand_ShouldNotCallAnyServiceMethod()
        {
            // Arrange
            var mockService = new Mock<IFileSystemService>();
            var processor = new CommandProcessor(mockService.Object);

            // Act
            processor.Execute("afssfasafashrhehrere", "");

            // Assert
            mockService.Verify(s => s.CreateFolder(It.IsAny<string>()), Times.Never);
            mockService.Verify(s => s.DeleteFolder(It.IsAny<string>()), Times.Never);
            mockService.Verify(s => s.ChangeDirectory(It.IsAny<string>()), Times.Never);
            mockService.Verify(s => s.ListContents(), Times.Never);
            mockService.Verify(s => s.AddFile(It.IsAny<string>()), Times.Never);
            mockService.Verify(s => s.RemoveFile(It.IsAny<string>()), Times.Never);
            mockService.Verify(s => s.PrintTree(), Times.Never);
        }
    }
}