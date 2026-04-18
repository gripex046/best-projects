using Spectre.Console;
using System;
using System.Collections.Generic;

namespace HomeWork25_03_2026
{
    internal static class FirstT
    {
        public static void Run()
        {
            var name = AnsiConsole.Prompt(new TextPrompt<string>("Enter your name:"));
            var charClass = AnsiConsole.Prompt(new SelectionPrompt<string>()
                .Title("Select your character class:")
                .AddChoices(new[] { "Warrior", "Mage", "Archer" }));

            var skills = AnsiConsole.Prompt(new MultiSelectionPrompt<string>()
                .Title("Select your skills:")
                .InstructionsText("(Press space to select, enter to confirm)")
                .AddChoices("Strength", "Magic", "Archery", "Stealth", "Defense", "Regeneration"));

            var table = new Table();
            table.Border(TableBorder.Rounded);
            table.AddColumn("[yellow]Attribute[/]");
            table.AddColumn("[green]Value[/]");

            table.AddRow("Name", $"[bold cyan]{name}[/]");
            table.AddRow("Class", charClass);
            table.AddRow("Skills", string.Join(", ", skills));

            AnsiConsole.Write(table);
        }
    }
}