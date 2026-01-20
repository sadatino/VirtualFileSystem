using SaldoBankTask.Cli;
using SaldoBankTask.Domain;
using SaldoBankTask.Services.Intefaces;

namespace SaldoBankTask.Services
{
    public class FileSystemService : IFileSystemService
    {
        private readonly VirtualFileSystem _vfs;

        public FileSystemService(VirtualFileSystem vfs)
        {
            _vfs = vfs;
        }

        public void CreateFolder(string name)
        {
            var exists = _vfs.Current.Children.Any(x => x.Name == name);

            if (exists)
            {
                Console.WriteLine("folder with this name already exists");
                return;
            }

            _vfs.Current.Children.Add(new Folder(name, _vfs.Current));
        }

        public void DeleteFolder(string name)
        {
            var folderToRemove = _vfs.Current.Children.FirstOrDefault(x => string.Equals(x.Name, name));

            if (folderToRemove == null)
            {
                Console.WriteLine($"No such folder: {name}\n");
                return;
            }

            _vfs.Current.Children.Remove(folderToRemove);
        }

        public void ChangeDirectory(string name)
        {
            if (string.Equals(name, ".."))
            {
                _vfs.Current = _vfs.Current.Parent ?? _vfs.Current;
                return;
            }

            var moveTo = _vfs.Current.Children.FirstOrDefault(x => x.Name == name);
            if (moveTo == null)
            {
                Console.WriteLine("No such folder\n");
                return;
            }

            _vfs.Current = moveTo;
        }

        public void AddFile(string fileName)
        {
            var files = _vfs.Current.Files;

            if (!string.IsNullOrEmpty(files.FirstOrDefault(x => string.Equals(x.Name, fileName))?.Name))
            {
                Console.WriteLine($"File with name {fileName} already exists\n");
                return;
            }

            _vfs.Current.Files.Add(new Domain.File(fileName));
        }

        public void RemoveFile(string fileName)
        {
            var remove = _vfs.Current.Files.FirstOrDefault(x => string.Equals(x.Name, fileName));

            if (remove == null)
            {
                Console.WriteLine($"Cant remove {fileName} because it doesnt exists");
                return;
            }

            _vfs.Current.Files.Remove(remove);
        }

        public void ListContents()
        {
            foreach (var folder in _vfs.Current.Children)
            {
                Console.Write($"[FOLDER] {folder.Name}\t");
            }

            foreach (var file in _vfs.Current.Files)
            {
                Console.Write($"[FILE] {file.Name}\t");
            }
        }

        public void PrintTree() => PrintFolder(_vfs.RootFolder, 0);

        private void PrintFolder(Folder folder, int level)
        {
            var folderNameLevel = $"{new string('\t', level)}{folder.Name}";
            var stick = $"{new string('\t', level)}|";

            Console.WriteLine(folderNameLevel);
            if (folder.Children.Count != 0)
            {
                Console.WriteLine(stick);
            }

            for (int i = 0; i < folder.Children.Count; i++)
            {
                PrintFolder(folder.Children[i], level + 1);
            }
        }
    }
}
