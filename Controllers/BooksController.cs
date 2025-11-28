using Spectre.Console;
using TCSA.LibraryManagementSystem.Models;
namespace TCSA.LibraryManagementSystem.Controllers;

internal class BooksController : BaseController, IBaseController
{
    public void ViewItems() 
    {
        Table table = new Table();
        table.Border(TableBorder.Rounded);

        table.AddColumn("[yellow]ID[/]");
        table.AddColumn("[yellow]Title[/]");
        table.AddColumn("[yellow]Author[/]");
        table.AddColumn("[yellow]Category[/]");
        table.AddColumn("[yellow]Location[/]");
        table.AddColumn("[yellow]Pages[/]");

        // Filtering only items of the book type
        IEnumerable<Book> books = MockDatabase.LibraryItems.OfType<Book>();
        

        foreach (Book book in books)
        {
            table.AddRow(
                book.Id.ToString(),
                $"[cyan]{book.Name}[/]",
                $"[cyan]{book.Author}[/]",
                $"[cyan]{book.Category}[/]",
                $"[cyan]{book.Location}[/]",
                book.Pages.ToString()
                );
        }

        AnsiConsole.Write(table);
        // Having the user press a key before continuint since without it the 
        //results wouldn't be visible.
        AnsiConsole.MarkupLine("Press any key to Continue");
        Console.ReadKey();
    }

    public void AddItem()
    {
        // Specte's Ask<T> method that is basically pyton's input function, you use the generic to
        //specify which type of variable you expect as an answer.
        string title = AnsiConsole.Ask<string>("Enter the [green]title[/] of the book to add:");
        string author = AnsiConsole.Ask<string>("Enther the [green]author[/] of the book");
        string category = AnsiConsole.Ask<string>("Enter the [green]category[/] of the book");
        string location = AnsiConsole.Ask<string>("Enter the [green]location[/] of the book");
        int pages = AnsiConsole.Ask<int>("Enter the [green]number of pages[/] of the book");

        // Check if the book exists to avoid duplication
        if (MockDatabase.LibraryItems.OfType<Book>().Any(b => b.Name.Equals(title, StringComparison.OrdinalIgnoreCase)))
        {
            DisplayMessage($"The book {title} already exists", "red");
        }
        else
        {
            Book newBook = new Book(MockDatabase.LibraryItems.Count + 1, title, author, category, location, pages);
            MockDatabase.LibraryItems.Add(newBook);
            DisplayMessage("Book added successfuly", "green");
        }

        DisplayMessage("Press Any Key to Continue");
        Console.ReadKey();
    }

    public void DeleteItem()
    {
        // checking if there are any books to delete and letting the user know
        if (MockDatabase.LibraryItems.Count == 0)
        {
            AnsiConsole.MarkupLine("[red]No books available to delete.[/]");
            Console.ReadKey();
            return;
        }

        // Show the list of all available books and letting the user choose with the neat
        //AnsiConsole arrow prompt (SelectionPrompt) which one to delete.
        Book bookToDelete = AnsiConsole.Prompt(
            new SelectionPrompt<Book>()
            .Title("Select a [red]book[/] to delete:")
            .UseConverter(b => $"{b.Name}")
            .AddChoices(MockDatabase.LibraryItems.OfType<Book>()));

        if (ConfirmDeletion(bookToDelete.Name)) 
        {
            if (MockDatabase.LibraryItems.Remove(bookToDelete))
                AnsiConsole.MarkupLine($"[green]Book [blue]{bookToDelete.Name}[/] deleted successfully[/]");
            else
                AnsiConsole.MarkupLine($"[red]Book [blue]{bookToDelete.Name}[/] not found[/]");
        }
        else
        {
            DisplayMessage("Cancelled deletion");
        }
            // Remove method to remove a book
            // The remove method returnsa bool, true if successful, false if it didn't find the argument


            AnsiConsole.MarkupLine("Press Any Key to Continue.");
        Console.ReadKey();
    }
}
