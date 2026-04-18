using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;

namespace GallowsTheGame
{
    internal class Game
    {
        internal record WordPuzzle(string Word, string Hint);

        private static readonly Random rng = new Random();
        private static readonly Dictionary<string, Queue<WordPuzzle>> wordQueues = new();

        static void DrawHangman(int mistakes)
        {
            var hangman = new string[6];
            hangman[0] = "  ┌───┐";
            hangman[1] = "  │   │";
            hangman[2] = mistakes > 0 ? "  O   │" : "      │";
            hangman[3] = mistakes == 2 ? "  |   │" :
                         mistakes == 3 ? " /|   │" :
                         mistakes >= 4 ? " /|\\ │" : "      │";
            hangman[4] = mistakes == 5 ? " /    │" :
                         mistakes >= 6 ? " / \\ │" : "      │";
            hangman[5] = "      │";
            foreach (var line in hangman)
                AnsiConsole.MarkupLine("[red]" + line + "[/]");
        }

        static string GetFilePath(string difficulty) => difficulty.ToLower() switch
        {
            "easy" => "easy_words.txt",
            "medium" => "medium_words.txt",
            "hard" => "hard_words.txt",
            _ => "easy_words.txt"
        };

        public static void SaveWordsToFile(List<WordPuzzle> words, string difficulty)
        {
            string filePath = GetFilePath(difficulty);
            var lines = words.Select(w => Convert.ToBase64String(Encoding.UTF8.GetBytes(w.Word + "|" + w.Hint)));
            File.WriteAllLines(filePath, lines);
        }

        public static List<WordPuzzle> LoadWordsFromFile(string difficulty)
        {
            string filePath = GetFilePath(difficulty);
            var list = new List<WordPuzzle>();
            if (!File.Exists(filePath)) return list;

            foreach (var line in File.ReadAllLines(filePath))
            {
                try
                {
                    string decoded = Encoding.UTF8.GetString(Convert.FromBase64String(line));
                    var parts = decoded.Split('|');
                    if (parts.Length == 2)
                        list.Add(new WordPuzzle(parts[0], parts[1]));
                }
                catch { }
            }
            return list;
        }

        public static void AddWordToFile(string word, string hint, string difficulty)
        {
            string filePath = GetFilePath(difficulty);
            string line = Convert.ToBase64String(Encoding.UTF8.GetBytes(word + "|" + hint));
            File.AppendAllLines(filePath, new[] { line });
        }

        public static void StartGame(string difficulty)
        {
            var words = LoadWordsFromFile(difficulty);
            if (words.Count == 0)
            {
                words = difficulty.ToLower() switch
                {
                    "easy" => new List<WordPuzzle>
                    {
                        new WordPuzzle("cat","A small pet that says meow"),
                        new WordPuzzle("dog","A loyal pet"),
                        new WordPuzzle("sun","Gives light during the day"),
                        new WordPuzzle("book","You read it to learn new things"),
                        new WordPuzzle("tree","It has leaves and branches"),
                        new WordPuzzle("pen","You write with it"),
                        new WordPuzzle("cup","You drink from it"),
                        new WordPuzzle("fish","Lives in water"),
                        new WordPuzzle("ball","You can throw or kick it"),
                        new WordPuzzle("car","A vehicle with four wheels"),
                        new WordPuzzle("bird","It flies in the sky"),
                        new WordPuzzle("milk","White drink from cows"),
                        new WordPuzzle("star","Shines in the night sky"),
                        new WordPuzzle("shoe","You wear it on your feet"),
                        new WordPuzzle("hat","You wear it on your head"),
                        new WordPuzzle("apple","A common fruit"),
                        new WordPuzzle("chair","You sit on it"),
                        new WordPuzzle("house","A place to live"),
                        new WordPuzzle("cake","Sweet dessert"),
                        new WordPuzzle("phone","Device to call people"),
                        new WordPuzzle("door","You open and close it"),
                        new WordPuzzle("water","You drink it"),
                        new WordPuzzle("bread","Basic food made from flour"),
                        new WordPuzzle("clock","Shows the time"),
                        new WordPuzzle("egg","Food from chickens"),
                        new WordPuzzle("table","You eat on it"),
                        new WordPuzzle("lamp","Gives light"),
                        new WordPuzzle("bag","You carry things in it"),
                        new WordPuzzle("key","Opens a lock")
                    },
                    "medium" => new List<WordPuzzle>
                    {
                        new WordPuzzle("giraffe","A tall animal with a long neck"),
                        new WordPuzzle("pyramid","A famous structure in Egypt"),
                        new WordPuzzle("volcano","An opening in the Earth's crust that can erupt"),
                        new WordPuzzle("dolphin","A smart marine mammal"),
                        new WordPuzzle("astronaut","A person who travels to space"),
                        new WordPuzzle("diamond","A precious gemstone"),
                        new WordPuzzle("sphinx","A mythical creature with lion's body"),
                        new WordPuzzle("telescope","Used to look at stars"),
                        new WordPuzzle("mountain","A high elevation of land"),
                        new WordPuzzle("desert","A dry sandy area"),
                        new WordPuzzle("cactus","A plant that stores water"),
                        new WordPuzzle("butterfly","Insect with colorful wings"),
                        new WordPuzzle("penguin","A bird that cannot fly"),
                        new WordPuzzle("balloon","Filled with air or gas"),
                        new WordPuzzle("camera","Used to take photos"),
                        new WordPuzzle("castle","A medieval fortress"),
                        new WordPuzzle("rocket","Flies into space"),
                        new WordPuzzle("violin","A string instrument"),
                        new WordPuzzle("jungle","Dense forest area"),
                        new WordPuzzle("planet","Celestial body orbiting a star"),
                        new WordPuzzle("bridge","Connects two places"),
                        new WordPuzzle("river","Flows with water"),
                        new WordPuzzle("forest","Large area with trees"),
                        new WordPuzzle("train","Moves on rails"),
                        new WordPuzzle("market","Place to buy goods"),
                        new WordPuzzle("school","Place to study"),
                        new WordPuzzle("doctor","Helps sick people"),
                        new WordPuzzle("museum","Place with historical objects"),
                        new WordPuzzle("stadium","Place for sports")
                    },
                    "hard" => new List<WordPuzzle>
                    {
                        new WordPuzzle("quizzical","Expressing puzzlement"),
                        new WordPuzzle("xylophone","A musical instrument with wooden bars"),
                        new WordPuzzle("mnemonic","A device to aid memory"),
                        new WordPuzzle("juxtaposition","Placing things side by side for comparison"),
                        new WordPuzzle("zephyr","A gentle breeze"),
                        new WordPuzzle("labyrinth","A complicated maze"),
                        new WordPuzzle("anachronism","Something out of its proper time"),
                        new WordPuzzle("cryptography","The art of writing secret codes"),
                        new WordPuzzle("photosynthesis","Process by which plants make food"),
                        new WordPuzzle("onomatopoeia","Words that imitate sounds"),
                        new WordPuzzle("kaleidoscope","A tube with mirrors creating patterns"),
                        new WordPuzzle("philosophy","Study of fundamental nature of knowledge"),
                        new WordPuzzle("ephemeral","Lasting for a very short time"),
                        new WordPuzzle("idiosyncrasy","A peculiar trait of a person"),
                        new WordPuzzle("perspicacious","Having keen insight"),
                        new WordPuzzle("serendipity","Unexpected good fortune"),
                        new WordPuzzle("ubiquitous","Present everywhere"),
                        new WordPuzzle("paradigm","A model or pattern"),
                        new WordPuzzle("quintessential","The perfect example"),
                        new WordPuzzle("mellifluous","Pleasant sounding"),
                        new WordPuzzle("eloquence","Fluent persuasive speech"),
                        new WordPuzzle("ambiguous","Having multiple meanings"),
                        new WordPuzzle("conundrum","A difficult problem"),
                        new WordPuzzle("aesthetic","Concerned with beauty"),
                        new WordPuzzle("benevolent","Kind and generous"),
                        new WordPuzzle("camaraderie","Mutual trust among friends"),
                        new WordPuzzle("metamorphosis","Transformation or change"),
                        new WordPuzzle("transcendent","Beyond ordinary limits"),
                        new WordPuzzle("equanimity","Calmness under stress")
                    },
                    _ => new List<WordPuzzle>()
                };
                SaveWordsToFile(words, difficulty);
            }

            if (!wordQueues.ContainsKey(difficulty))
            {
                wordQueues[difficulty] = new Queue<WordPuzzle>(words.OrderBy(_ => rng.Next()));
            }

            var puzzle = wordQueues[difficulty].Dequeue();
            wordQueues[difficulty].Enqueue(puzzle);

            PlayGame(puzzle);
        }

        static void PlayGame(WordPuzzle puzzle)
        {
            string word = puzzle.Word.ToLower();
            string hint = puzzle.Hint;

            char[] guessedWord = word.Select(c => '_').ToArray();
            List<char> wrongLetters = new();
            int mistakes = 0;
            int maxMistakes = 6;

            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();

            while (mistakes < maxMistakes && new string(guessedWord) != word)
            {
                Console.Clear();
                DrawHangman(mistakes);

                AnsiConsole.MarkupLine($"Hint: [yellow]{hint}[/]");
                AnsiConsole.MarkupLine($"Word: [cyan]{string.Join(" ", guessedWord)}[/]");
                AnsiConsole.MarkupLine($"Wrong letters: [red]{string.Join(", ", wrongLetters)}[/]");

                var input = AnsiConsole.Prompt(
                    new TextPrompt<string>("Enter a letter or guess the full word:")
                        .Validate(c => !string.IsNullOrWhiteSpace(c) ? ValidationResult.Success() : ValidationResult.Error("[red]Please enter something[/]"))
                );

                input = input.ToLower().Trim();

                if (input.Length == 1)
                {
                    char letter = input[0];

                    if (guessedWord.Contains(letter) || wrongLetters.Contains(letter))
                    {
                        AnsiConsole.MarkupLine("[red]You already guessed that letter[/]");
                        System.Threading.Thread.Sleep(1000);
                        continue;
                    }

                    if (word.Contains(letter))
                    {
                        for (int i = 0; i < word.Length; i++)
                            if (word[i] == letter)
                                guessedWord[i] = letter;

                        AnsiConsole.MarkupLine("[green]Correct![/]");
                    }
                    else
                    {
                        wrongLetters.Add(letter);
                        mistakes++;
                        AnsiConsole.MarkupLine("[red]Wrong![/]");
                    }
                }
                else
                {
                    if (input == word)
                    {
                        guessedWord = word.ToCharArray();
                        break;
                    }
                    else
                    {
                        mistakes++;
                        AnsiConsole.MarkupLine("[red]Wrong word![/]");
                    }
                }

                System.Threading.Thread.Sleep(1000);
            }

            stopwatch.Stop();
            Console.Clear();
            DrawHangman(mistakes);

            AnsiConsole.MarkupLine(new string('-', 40));
            AnsiConsole.MarkupLine($"Word: [yellow]{word}[/]");
            AnsiConsole.MarkupLine($"Time: [green]{stopwatch.Elapsed.TotalSeconds:F1}[/] seconds");
            AnsiConsole.MarkupLine($"Mistakes: [red]{mistakes}[/] of {maxMistakes}");
            AnsiConsole.MarkupLine($"Wrong letters: [red]{string.Join(", ", wrongLetters)}[/]");

            bool won = new string(guessedWord) == word;
            if (won)
                AnsiConsole.MarkupLine("[bold green]You won![/]");
            else
                AnsiConsole.MarkupLine("[bold red]You lost![/]");

            AnsiConsole.MarkupLine(new string('-', 40));

            SaveStats(word, won, mistakes, stopwatch.Elapsed.TotalSeconds, wrongLetters);
        }

        public static void SaveStats(string word, bool won, int mistakes, double time, List<char> wrongLetters)
        {
            string statsFile = "stats.json";
            var stat = new
            {
                Word = word,
                Won = won,
                Mistakes = mistakes,
                Time = time,
                WrongLetters = wrongLetters
            };

            var stats = new List<object>();
            if (File.Exists(statsFile))
            {
                string json = File.ReadAllText(statsFile);
                stats = JsonSerializer.Deserialize<List<object>>(json) ?? new List<object>();
            }

            stats.Add(stat);
            File.WriteAllText(statsFile, JsonSerializer.Serialize(stats, new JsonSerializerOptions { WriteIndented = true }));
        }
    }
}