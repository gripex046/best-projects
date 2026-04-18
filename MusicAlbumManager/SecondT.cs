using Spectre.Console;
using Spectre.Console.Rendering;
using System;
using System.Collections.Generic;
using System.Text;

namespace HomeWork25_03_2026
{
    internal class SecondT
    {
        public static void Run()
        {
            AnsiConsole.Status()
                .Start("Initializing ship systems...", ctx =>
                {
                    Thread.Sleep(1000);
                });

            AnsiConsole.Progress()
                .Start(ctx =>
                {
                    var fuelTask = ctx.AddTask("Fuel", maxValue: 100);
                    var oxygenTask = ctx.AddTask("Oxygen", maxValue: 100);

                    while (!ctx.IsFinished)
                    {
                        fuelTask.Increment(5);
                        oxygenTask.Increment(3);
                        Thread.Sleep(100);
                    }
                });
            var crewTable = new Table();
            crewTable.AddColumn("Name");
            crewTable.AddColumn("Role");
            crewTable.AddColumn("Status");

            crewTable.AddRow("Alice", "Captain", "Ready");
            crewTable.AddRow("Bob", "Engineer", "Ready");
            crewTable.AddRow("Eve", "Pilot", "Ready");

            var systemsPanel = new Panel("[green]Systems OK[/]")
            {
                Border = BoxBorder.Double,
                Padding = new Padding(1, 1),
                Header = new PanelHeader("[yellow]Ship Systems[/]")
            };

            AnsiConsole.Write(
                new Columns(new IRenderable[] { crewTable, systemsPanel })
            );

            var destination = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("Where do we head next?")
                    .AddChoices("Mars", "Moon", "Asteroid Belt", "Jupiter Orbit")
            );

            AnsiConsole.MarkupLine($"[bold cyan]Preparing course to {destination}![/]");
        }
    }
}