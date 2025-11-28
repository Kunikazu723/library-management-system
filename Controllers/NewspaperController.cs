using Spectre.Console;
using TCSA.LibraryManagementSystem.Models;

namespace TCSA.LibraryManagementSystem.Controllers
{
    internal class NewspaperController : IBaseController
    {
        public void  ViewItems()
        {
            var table = new Table();
            string[] labels = [
                "[yellow]ID[/]", 
                "[yellow]Title[/]", 
                "[yellow]Publisher[/]", 
                "[yellow]Publish Date[/]",
                "[yellow]Location[/]"
                ];
            table.AddColumns(labels);

            var newspapers = MockDatabase.LibraryItems.OfType<Newspaper>();

            foreach (var newspaper in newspapers)
            {
                table.AddRow(
                    newspaper.Id.ToString(),
                    $"[cyan]{newspaper.Name}[/]",
                    $"[cyan]{newspaper.Publisher}[/]",
                    $"[cyan]{newspaper.PublishDate:yyyy-MM-dd}[/]",
                    $"[blue]{newspaper.Location}[/]"
                );
            }

            AnsiConsole.Write(table);
            AnsiConsole.MarkupLine("Press Any Key to Continue.");
            Console.ReadKey();
        }

        public void AddItem()
        {
            var title = AnsiConsole.Ask<string>("Enter the [green]title[/] of the newspaper to add:");
            var publisher = AnsiConsole.Ask<string>("Enter the [green]publisher[/] of the newspaper:");
            var publishDate = AnsiConsole.Ask<DateTime>("Enter the [green]publish date[/] of the newspaper (yyyy-MM-dd):");
            var location = AnsiConsole.Ask<string>("Enter the [green]location[/] of the newspaper:");

            if (MockDatabase.LibraryItems.OfType<Newspaper>().Any(n => n.Name.Equals(title, StringComparison.OrdinalIgnoreCase)))
            {
                AnsiConsole.MarkupLine("[red]This newspaper already exists.[/]");
            }
            else
            {
                var newNewspaper = new Newspaper(MockDatabase.LibraryItems.Count + 1, title, publisher, publishDate, location);
                MockDatabase.LibraryItems.Add(newNewspaper);
                AnsiConsole.MarkupLine("[green]Newspaper added successfully![/]");
            }

            AnsiConsole.MarkupLine("Press Any Key to Continue.");
            Console.ReadKey();
        }

        public void DeleteItem()
        {
            if (MockDatabase.LibraryItems.OfType<Newspaper>().Count() == 0)
            {
                AnsiConsole.MarkupLine("[red]No newspapers available to delete.[/]");
                Console.ReadKey();
                return;
            }

            var newspaperToDelete = AnsiConsole.Prompt(
                new SelectionPrompt<Newspaper>()
                    .Title("Select a [red]newspaper[/] to delete:")
                    .UseConverter(n => $"{n.Name} (Published on {n.PublishDate:yyyy-MM-dd})")
                    .AddChoices(MockDatabase.LibraryItems.OfType<Newspaper>()));

            if (MockDatabase.LibraryItems.Remove(newspaperToDelete))
            {
                AnsiConsole.MarkupLine("[red]Newspaper deleted successfully![/]");
            }
            else
            {
                AnsiConsole.MarkupLine("[red]Newspaper not found.[/]");
            }

            AnsiConsole.MarkupLine("Press Any Key to Continue.");
            Console.ReadKey();
        }
    }
}
