using Spectre.Console;

namespace GallowsTheGame
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                var choice = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .Title("Welcome to [green]Gallows The Game[/]. Please select an option:")
                        .AddChoices(new[] {
                            "Start Game",
                            "Exit"
                        }));

                switch (choice)
                {
                    case "Start Game":
                        var difficulty = AnsiConsole.Prompt(
                            new SelectionPrompt<string>()
                                .Title("Select a difficulty level:")
                                .AddChoices(new[] {
                                    "Easy",
                                    "Medium",
                                    "Hard"
                                }));

                        Game.StartGame(difficulty.ToLower());
                        break;

                    case "Exit":
                        AnsiConsole.MarkupLine("[red]Exiting the game. Goodbye![/]");
                        return;
                }
            }
        }
    }
}