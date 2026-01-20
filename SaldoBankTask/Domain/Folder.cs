
using System.Text.Json.Serialization;

namespace SaldoBankTask.Domain
{
    public class Folder : ItemName
    {
        public Folder? Parent { get; set; }

        public List<Folder> Children { get; set; } = [];

        public List<File> Files { get; set; } = [];

        public Folder() { }

        public Folder(string name, Folder? parent)
        {
            Name = name;
            Parent = parent;
        }
    }
}
