using SaldoBankTask.Domain;
using System.Text.Json.Serialization;

namespace SaldoBankTask.Cli
{
    public class VirtualFileSystem
    {
        public Folder RootFolder { get; set; }

        [JsonIgnore]
        public Folder Current { get; set; } 

        public VirtualFileSystem()
        {
            RootFolder = new Folder("root", null);
            Current = RootFolder;
        }
    }
}
