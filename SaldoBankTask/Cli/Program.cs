using SaldoBankTask.Services;
using SaldoBankTask.Storage;

namespace SaldoBankTask.Cli
{
    public class Program
    {
        private const string Exit = "exit";
        private const string JsonFileName = "vfs.json";

        static async Task Main(string[] args)
        {
            var storage = new FileStorage(JsonFileName);

            var vfs = await storage.Load();
            var fileSystemService = new FileSystemService(vfs);
            var prcssr = new CommandProcessor(fileSystemService);

            Console.WriteLine("opening windows 1.0 cmd");
            ShowHelp();

            try
            {
                while (true)
                {
                    Console.Write($"\n<{vfs.Current.Name}>");
                    var input = Console.ReadLine() ?? string.Empty;

                    if (string.IsNullOrEmpty(input))
                    {
                        Console.WriteLine("empty input");
                        continue;
                    }

                    if (string.Equals(input, Exit))
                    {
                        _ = storage.Save(vfs);
                        break;
                    }

                    var entries = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);

                    var command = entries[0].ToLower() ?? string.Empty;
                    var prop = string.Join(" ", entries.Skip(1));

                    prcssr.Execute(command, prop);
                }
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        private static void ShowHelp()
        {
            Console.WriteLine("commands:");
            Console.WriteLine("  mkdir <name>        - create a new virtual folder");
            Console.WriteLine("  rmdir <name>        - remove a virtual folder");
            Console.WriteLine("  cd <name>           - navigate to a folder (use '..' for parent)");
            Console.WriteLine("  ls                  - list contents of current folder");
            Console.WriteLine("  add <fileName>      - add a virtual file");
            Console.WriteLine("  rm <fileName>       - remove a file from virtual folder");
            Console.WriteLine("  tree                - display full folder tree");
            Console.WriteLine("  exit                - save and exit application");
            Console.WriteLine();
        }
    }
}
