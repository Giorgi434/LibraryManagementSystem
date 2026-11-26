using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.UI;

// Base class that runs a menu loop and handles errors in one place.
public abstract class MenuBase
{
    // The heading shown above the menu.
    protected abstract string Title { get; }

    // The label of the option that leaves the menu.
    protected virtual string ExitLabel => "Log out";

    // The numbered actions provided by each menu.
    protected abstract IReadOnlyList<(string Label, Action Run)> Options { get; }

    // Shows the menu until the exit option is chosen.
    public void Show()
    {
        while (true)
        {
            Console.WriteLine($"\n=== {Title} ===");
            var options = Options;
            for (int i = 0; i < options.Count; i++)
                Console.WriteLine($"{i + 1}. {options[i].Label}");
            Console.WriteLine($"0. {ExitLabel}");

            try
            {
                string choice = ConsoleInput.Choice();
                if (choice == "0")
                    return;

                // Accept only a listed option number.
                if (!int.TryParse(choice, out int number) || number < 1 || number > options.Count)
                {
                    Console.WriteLine("Invalid option. Please try again.");
                    continue;
                }

                options[number - 1].Run();
                ConsoleInput.Pause();
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("Action cancelled.");
            }
            catch (LibraryException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}