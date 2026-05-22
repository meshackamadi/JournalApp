using System;
using JournalApp;

namespace JournalApp
{
    class Program
    {
        /* 
           EXCEEDING REQUIREMENTS:
           1. Added mood tracking to each entry (user rates mood 1-5).
           2. Option to edit the last entry (fix typos or add more details).
           3. Auto-backup feature when saving (creates .backup file).
           4. Proper CSV escaping (handles quotes and separators inside content).
           5. Additional prompts beyond the required five.

           This makes the journal more practical, resilient, and user-friendly.
        */

        static void Main(string[] args)
        {
            Journal journal = new Journal();
            PromptGenerator promptGen = new PromptGenerator();
            bool running = true;

            while (running)
            {
                Console.WriteLine("\n📓 JOURNAL PROGRAM");
                Console.WriteLine("1. Write a new entry");
                Console.WriteLine("2. Display journal");
                Console.WriteLine("3. Save journal to file");
                Console.WriteLine("4. Load journal from file");
                Console.WriteLine("5. Edit last entry");
                Console.WriteLine("6. Exit");
                Console.Write("Choose an option: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        WriteNewEntry(journal, promptGen);
                        break;
                    case "2":
                        journal.DisplayAll();
                        break;
                    case "3":
                        Console.Write("Enter filename to save (e.g., myjournal.txt): ");
                        string saveFile = Console.ReadLine();
                        journal.SaveWithBackup(saveFile); // Auto-backup
                        break;
                    case "4":
                        Console.Write("Enter filename to load: ");
                        string loadFile = Console.ReadLine();
                        journal.LoadFromFile(loadFile);
                        break;
                    case "5":
                        EditLastEntry(journal);
                        break;
                    case "6":
                        running = false;
                        Console.WriteLine("Goodbye!");
                        break;
                    default:
                        Console.WriteLine("Invalid option. Try again.");
                        break;
                }
            }
        }

        static void WriteNewEntry(Journal journal, PromptGenerator promptGen)
        {
            string prompt = promptGen.GetRandomPrompt();
            Console.WriteLine($"\n📝 Prompt: {prompt}");
            Console.Write("Your response: ");
            string response = Console.ReadLine();

            // Exceeds: Ask for mood
            Console.Write("Rate your mood today (1=Terrible, 5=Excellent): ");
            string moodInput = Console.ReadLine();
            string mood = moodInput switch
            {
                "1" => "😞 Terrible",
                "2" => "🙁 Sad",
                "3" => "😐 Neutral",
                "4" => "🙂 Good",
                "5" => "😄 Excellent",
                _ => "Not rated"
            };

            string date = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
            Entry newEntry = new Entry(date, prompt, response, mood);
            journal.AddEntry(newEntry);
            Console.WriteLine("\n✅ Entry added!\n");
        }

        static void EditLastEntry(Journal journal)
        {
            Console.Write("\nEnter new response for last entry: ");
            string newResponse = Console.ReadLine();
            Console.Write("Enter new mood rating (1-5): ");
            string newMoodInput = Console.ReadLine();
            string newMood = newMoodInput switch
            {
                "1" => "😞 Terrible",
                "2" => "🙁 Sad",
                "3" => "😐 Neutral",
                "4" => "🙂 Good",
                "5" => "😄 Excellent",
                _ => "Not rated"
            };

            if (journal.EditLastEntry(newResponse, newMood))
                Console.WriteLine("\n✅ Last entry updated.\n");
            else
                Console.WriteLine("\n⚠️ No entries to edit.\n");
        }
    }
}
