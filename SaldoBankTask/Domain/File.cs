
namespace SaldoBankTask.Domain
{
    public class File : ItemName
    {
        public DateTime Created { get; set; }

        public File(string name)
        {
            Name = name;
            Created = DateTime.Now;
        }
    }
}
