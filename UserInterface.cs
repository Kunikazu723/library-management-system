using Spectre.Console;
using static TCSA.LibraryManagementSystem.Enums;
using TCSA.LibraryManagementSystem.Controllers;
namespace TCSA.LibraryManagementSystem
{
    internal class UserInterface
    {
        private readonly BooksController _booksController = new();
        private readonly MagazineController _magazineController = new();
        private readonly NewspaperController _newspaperController = new();
        internal void MainMenu()
        {
            while (true)
            {
                Console.Clear();

                var actionChoice = AnsiConsole.Prompt(
                    new SelectionPrompt<MenuAction>()
                    .Title("What do you want to do next?")
                    .UseConverter(choice => Enums.MakePresentable(choice.ToString()))
                    .AddChoices(Enum.GetValues<MenuAction>()));
                if (actionChoice == MenuAction.Exit)
                {
                    return;
                }
                var itemTypeChoice = AnsiConsole.Prompt(
                    new SelectionPrompt<ItemType>()
                    .Title("Select the type of item:")
                    .AddChoices(Enum.GetValues<ItemType>())
                    );


                switch (actionChoice)
                {
                    case MenuAction.ViewItems:
                        ViewItems(itemTypeChoice);
                        break;

                    case MenuAction.AddItem:
                        AddItem(itemTypeChoice);
                        break;

                    case MenuAction.DeleteItem:
                        DeleteItem(itemTypeChoice);
                        break;
                }
            }
        }

        private void ViewItems(ItemType itemType)
        {
            switch (itemType)
            {
                case ItemType.Book:
                    _booksController.ViewItems();
                    break;
                case ItemType.Magazine:
                    _magazineController.ViewItems();
                    break;
                case ItemType.Newspaper:
                    _newspaperController.ViewItems();
                    break;
            }
        }

        private void AddItem(ItemType itemType)
        {
            switch (itemType)
            {
                case ItemType.Book:
                    _booksController.AddItem();
                    break;
                case ItemType.Magazine:
                    _magazineController.AddItem();
                    break;
                case ItemType.Newspaper:
                    _newspaperController.AddItem();
                    break;
            }
        }

        private void DeleteItem(ItemType itemType)
        {
            switch (itemType)
            {
                case ItemType.Book:
                    _booksController.DeleteItem();
                    break;
                case ItemType.Magazine:
                    _magazineController.DeleteItem();
                    break;
                case ItemType.Newspaper:
                    _newspaperController.DeleteItem();
                    break;
            }
        }
    }
}
