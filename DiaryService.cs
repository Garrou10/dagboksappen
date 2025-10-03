using System.Text.Json;

public class DiaryService
{
    private const string FilePath = "diary.json";
    private const string ErrorLogPath = "error.log";

    public List<DiaryEntry> Entries { get; private set; } = new();
    public Dictionary<DateTime, DiaryEntry> EntryDict { get; private set; } = new();

    public void LoadFromFile()
    {
        try
        {
            if (!File.Exists(FilePath))
            {
                Console.WriteLine("Ingen dagbok hittades. Skapar ny.");
                return;
            }

            string json = File.ReadAllText(FilePath);
            var loaded = JsonSerializer.Deserialize<List<DiaryEntry>>(json);
            if (loaded != null)
            {
                Entries = loaded;
                EntryDict = loaded.ToDictionary(e => e.Date.Date, e => e);
            }
            Console.WriteLine($"Laddade {Entries.Count} anteckningar.");
        }
        catch (Exception ex)
        {
            LogError($"Fel vid inläsning: {ex.Message}");
            Console.WriteLine("Kunde inte läsa dagbok – startar med tom lista.");
        }
    }

    public void SaveToFile()
    {
        try
        {
            string json = JsonSerializer.Serialize(Entries, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(FilePath, json);
            Console.WriteLine("Dagbok sparad!");
        }
        catch (Exception ex)
        {
            LogError($"Fel vid sparning: {ex.Message}");
            Console.WriteLine("Kunde inte spara dagbok.");
        }
    }

    public void AddEntry(DateTime date, string text)
    {
        var entry = new DiaryEntry { Date = date, Text = text };
        Entries.Add(entry);
        EntryDict[date.Date] = entry;
    }

    public DiaryEntry? FindByDate(DateTime date)
    {
        return EntryDict.TryGetValue(date.Date, out var entry) ? entry : null;
    }

    // VG: Ta bort eller uppdatera
    public bool RemoveEntry(DateTime date)
    {
        if (EntryDict.Remove(date.Date))
        {
            Entries.RemoveAll(e => e.Date.Date == date.Date);
            return true;
        }
        return false;
    }

    public bool UpdateEntry(DateTime date, string newText)
    {
        if (EntryDict.TryGetValue(date.Date, out var entry))
        {
            entry.Text = newText;
            return true;
        }
        return false;
    }

    private void LogError(string message)
    {
        try
        {
            File.AppendAllText(ErrorLogPath, $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}{Environment.NewLine}");
        }
        catch { /* Tyst misslyckande för error log */ }
    }
}