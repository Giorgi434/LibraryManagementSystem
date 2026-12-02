using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.UI;

// Runs menu actions asynchronously and handles errors.
public abstract class MenuBase
{
    protected abstract string Title { get; }

    protected virtual string ExitLabel => "Log out";

    // Each menu action can now run asynchronously.
    protected abstract IReadOnlyList<(string Label, Func<Task> Run)> Options
    {
        get;
    }

    // Displays the menu until the exit option is chosen.
    public async Task ShowAsync()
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

                if (!int.TryParse(choice, out int number) ||
                    number < 1 ||
                    number > options.Count)
                {
                    Console.WriteLine(
                        "Invalid option. Please try again.");

                    continue;
                }

                await options[number - 1].Run();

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