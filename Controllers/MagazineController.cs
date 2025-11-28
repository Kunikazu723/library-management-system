using Spectre.Console;
using TCSA.LibraryManagementSystem.Models;
namespace TCSA.LibraryManagementSystem.Controllers

{
    internal class MagazineController : IBaseController
    {
        public void ViewItems()
        {
            var table = new Table();

            table.Border(TableBorder.Rounded);
            table.AddColumn("[yellow]ID[/]");
            table.AddColumn("[yellow]Title[/]");
            table.AddColumn("[yellow]Publisher[/]");
            table.AddColumn("[yellow]Publish Date[/]");
            table.AddColumn("[yellow]Issue Number[/]");
            table.AddColumn("[yellow]Location[/]");

            var magazines = MockDatabase.LibraryItems.OfType<Magazine>();

            foreach (var magazine in magazines)
            {
                table.AddRow(
                    magazine.Id.ToString(),
                    $"[cyan]{magazine.Publisher}[/]",
                    $"[cyan]{magazine.PublishDate:MMMM dd, yyyy}[/]",
                    magazine.IssueNumber.ToString(),
                    $"[blue]{magazine.Location}[/]"
                    );
            }

            AnsiConsole.Write(table);
            AnsiConsole.MarkupLine("Press any key to continue");
            Console.ReadKey();
        }

        public void AddItem()
        {
            var title = AnsiConsole.Ask<string>("Enter the [green]title[/] of the Magazine:");
            var publisher = AnsiConsole.Ask<string>("Enther the [green]publisher[/] of the Magazine");
            var publishDate = AnsiConsole.Console.Ask<DateTime>("Enter the [green]publish date[/] of the magazine (yyyy-mm-dd:");
            var location = AnsiConsole.Ask<string>("Enter the [green]location[/] of the magazine:");
            var issueNumber = AnsiConsole.Ask<int>("Enter the [green]issue number[/] of the magazine:");

            // Check if the magazine exists
            if (MockDatabase.LibraryItems.OfType<Magazine>().Any(m => m.Name.Equals(title, StringComparison.OrdinalIgnoreCase)))
            {
                AnsiConsole.MarkupLine($"Magazine [green]{title}[/] already exists");
            }
            else
            {
                var newMagazine = new Magazine(MockDatabase.LibraryItems.Count + 1, title, publisher, publishDate, location, issueNumber);
                MockDatabase.LibraryItems.Add(newMagazine);
                AnsiConsole.WriteLine("[green]Magazine added successfully[/]");
            }

            AnsiConsole.MarkupLine("Press Any Key to Continue");
            Console.ReadKey();
        }
        public void DeleteItem()
        {
            if (MockDatabase.LibraryItems.OfType<Magazine>().Count() == 0)
            {
                AnsiConsole.MarkupLine("[red]No Magazines available to delete.[/]");
                Console.ReadKey();
                return;
            }
            else
            {
                var magazineToDelete = AnsiConsole.Prompt(
                    new SelectionPrompt<Magazine>()
                    .Title("Select a [red]Magazine[/] to delete")
                    .UseConverter(m => $"{m.Name} (Issue {m.IssueNumber}")
                    .AddChoices(MockDatabase.LibraryItems.OfType<Magazine>())
                    );

                if (MockDatabase.LibraryItems.Remove(magazineToDelete))
                {
                    AnsiConsole.MarkupLine($"[red]Magazine {magazineToDelete.Name} deleted successfuly[/]");
                }
                else
                {
                    AnsiConsole.MarkupLine($"[red]Magazine {magazineToDelete.Name} not found[/]");
                }

                AnsiConsole.MarkupLine("Press Any Key to Continue");
                Console.ReadKey();
            }
        }
    }
}
