
namespace SaldoBankTask.Services.Intefaces
{
    public interface IFileSystemService
    {
        void CreateFolder(string name);

        void DeleteFolder(string name);

        void ChangeDirectory(string name);

        void AddFile(string fileName);

        void RemoveFile(string fileName);

        void ListContents();

        void PrintTree();
    }
}
