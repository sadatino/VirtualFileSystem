using SaldoBankTask.Domain;

namespace SaldoBankTask.Services.Intefaces
{
    interface ICommandProcessor
    {
        void Execute(string command, string property);
    }
}
