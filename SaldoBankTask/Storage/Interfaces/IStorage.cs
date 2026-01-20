using SaldoBankTask.Domain;

namespace SaldoBankTask.Storage.Interfaces
{
    interface IStorage
    {
        Task<VirtualFileSystem> Load();

        Task Save(VirtualFileSystem virtualFileSystem);
    }
}
