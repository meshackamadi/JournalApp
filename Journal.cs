using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace JournalApp
{
    public class Journal
    {
        private List<Entry> _entries;

        public Journal()
        {
            _entries = new List<Entry>();
        }

        public void AddEntry(Entry entry)
        {
            _entries.Add(entry);
        }

        public void DisplayAll()
        {
            if (_entries.Count == 0)
            {
                Console.WriteLine("\n📭 No journal entries found.\n");
                return;
            }

            Console.WriteLine("\n📔 JOURNAL ENTRIES:\n");
            foreach (var entry in _entries)
            {
                Console.WriteLine(entry);
                Console.WriteLine("-----------------------------------");
            }
        }

        public void SaveToFile(string filename)
        {
            try
            {
                using (StreamWriter writer = new StreamWriter(filename))
                {
                    foreach (var entry in _entries)
                    {
                        writer.WriteLine(entry.ToCsvRow());
                    }
                }
                Console.WriteLine($"\n✅ Journal saved to {filename}\n");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n❌ Error saving file: {ex.Message}\n");
            }
        }

        public void LoadFromFile(string filename)
        {
            if (!File.Exists(filename))
            {
                Console.WriteLine($"\n❌ File {filename} does not exist.\n");
                return;
            }

            try
            {
                var newEntries = new List<Entry>();
                using (StreamReader reader = new StreamReader(filename))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        if (!string.IsNullOrWhiteSpace(line))
                        {
                            var entry = Entry.FromCsvRow(line);
                            if (entry != null)
                                newEntries.Add(entry);
                        }
                    }
                }
                _entries = newEntries;
                Console.WriteLine($"\n✅ Loaded {_entries.Count} entries from {filename}\n");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n❌ Error loading file: {ex.Message}\n");
            }
        }

        // Exceeds: Edit last entry
        public bool EditLastEntry(string newResponse, string newMood)
        {
            if (_entries.Count == 0) return false;
            var last = _entries[_entries.Count - 1];
            last.Response = newResponse;
            last.Mood = newMood;
            return true;
        }

        // Exceeds: Auto-backup on save
        public void SaveWithBackup(string filename)
        {
            if (File.Exists(filename))
            {
                string backupName = filename + ".backup";
                File.Copy(filename, backupName, true);
                Console.WriteLine($"📁 Auto-backup created: {backupName}");
            }
            SaveToFile(filename);
        }
    }
}