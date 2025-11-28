using Spectre.Console;
using System.ComponentModel.DataAnnotations;

namespace TCSA.LibraryManagementSystem
{
    internal class Enums
    {
        internal enum MenuAction
        {
            ViewItems,
            AddItem,
            DeleteItem,
            Exit
        }

        internal enum ItemType
        {
            Book,
            Magazine,
            Newspaper
        }

        internal static string MakePresentable(string value)
        {
            string splittedString = string.Concat(
                    value.Select(
                            (ch, i) => i > 0 && char.IsUpper(ch) ? " " + ch : ch.ToString()
                        )
                );

            return splittedString;
        }
    }
}
