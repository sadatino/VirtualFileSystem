using SaldoBankTask.Services.Intefaces;

namespace SaldoBankTask.Services
{
    public class CommandProcessor : ICommandProcessor
    {
        private readonly IFileSystemService _fileSystemService;

        public CommandProcessor(IFileSystemService fileSystemService)
        {
            _fileSystemService = fileSystemService;
        }

        public void Execute(string command, string property)
        {
            switch (command)
            {
                case "mkdir":
                    _fileSystemService.CreateFolder(property);
                    break;

                case "rmdir":
                    _fileSystemService.DeleteFolder(property);
                    break;

                case "cd":
                    _fileSystemService.ChangeDirectory(property);
                    break;

                case "ls":
                    _fileSystemService.ListContents();
                    break;

                case "add":
                    _fileSystemService.AddFile(property);
                    break;

                case "rm":
                    _fileSystemService.RemoveFile(property);
                    break;

                case "tree":
                    _fileSystemService.PrintTree();
                    break;

                default:
                    Console.WriteLine($"unknown command: {command}\n");
                    break;
            }
        }
    }
}
