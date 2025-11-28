using Spectre.Console;

namespace TCSA.LibraryManagementSystem.Controllers
{
    internal class BaseController
    {
        protected void DisplayMessage(string message, string color = "yellow")
        {
            AnsiConsole.MarkupLine($"[{color}]{message}[/]");
        }

        protected bool ConfirmDeletion(string itemName)
        {
            var confirmDeletion = AnsiConsole.Confirm($"Are you sure you want to delete [red]{itemName}[/]?");
            return confirmDeletion;
        }
    }
}
