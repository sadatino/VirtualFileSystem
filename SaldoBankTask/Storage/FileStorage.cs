using SaldoBankTask.Domain;
using SaldoBankTask.Storage.Interfaces;
using System.Text.Json;
using System.Text.Json.Serialization;
using IoFile = System.IO.File;

namespace SaldoBankTask.Storage
{
    public class FileStorage : IStorage
    {
        private string StorageFileName {  get; set; }
        private readonly JsonSerializerOptions _jsonOptions;

        public FileStorage(string fileName)
        {
            StorageFileName = fileName;

            _jsonOptions = new JsonSerializerOptions
            {
                ReferenceHandler = ReferenceHandler.Preserve
            };
        }

        public async Task<VirtualFileSystem> Load()
        {
            if (!IoFile.Exists(StorageFileName))
            {
                return new VirtualFileSystem();
            }

            var json = await (IoFile.ReadAllTextAsync(StorageFileName));
            var result = JsonSerializer.Deserialize<VirtualFileSystem>(json, _jsonOptions);

            if (result == null)
            {
                return new VirtualFileSystem();
            }

            result.Current = result.RootFolder;
            return result;
        }

        public async Task Save(VirtualFileSystem virtualFileSystem)
        {
            var json = JsonSerializer.Serialize(virtualFileSystem, _jsonOptions);
            await (IoFile.WriteAllTextAsync(StorageFileName, json));
        }
    }
}
