using System;

namespace JournalApp
{
    public class Entry
    {
        public string Date { get; set; }
        public string Prompt { get; set; }
        public string Response { get; set; }
        public string Mood { get; set; } // Exceeds: Added mood tracking

        public Entry(string date, string prompt, string response, string mood = "")
        {
            Date = date;
            Prompt = prompt;
            Response = response;
            Mood = mood;
        }

        public override string ToString()
        {
            return $"[{Date}] {Prompt}\nResponse: {Response}\nMood: {(string.IsNullOrEmpty(Mood) ? "Not recorded" : Mood)}\n";
        }

        // For CSV export with proper escaping
        public string ToCsvRow()
        {
            return $"{EscapeForCsv(Date)}|{EscapeForCsv(Prompt)}|{EscapeForCsv(Response)}|{EscapeForCsv(Mood)}";
        }

        private string EscapeForCsv(string field)
        {
            if (string.IsNullOrEmpty(field)) return "";
            if (field.Contains("|") || field.Contains("\""))
                return "\"" + field.Replace("\"", "\"\"") + "\"";
            return field;
        }

        public static Entry FromCsvRow(string row)
        {
            // Simple split on | (assumes no | inside escaped quotes for core simplicity)
            var parts = row.Split('|');
            if (parts.Length >= 3)
            {
                string date = parts[0].Trim('"');
                string prompt = parts[1].Trim('"');
                string response = parts[2].Trim('"');
                string mood = parts.Length > 3 ? parts[3].Trim('"') : "";
                return new Entry(date, prompt, response, mood);
            }
            return null;
        }
    }
}