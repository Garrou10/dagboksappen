
using System.Globalization;

class Program
{
    static void Main(string[] args)
    {
        var service = new DiaryService();
        service.LoadFromFile();

        while (true)
        {
            ShowMenu();
            string input = Console.ReadLine();
            if (!int.TryParse(input, out int choice))
            {
                Console.WriteLine("Ogiltigt val.");
                continue;
            }

            switch (choice)
            {
                case 1:
                    AddNewEntry(service);
                    break;
                case 2:
                    ListAllEntries(service);
                    break;
                case 3:
                    SearchByDate(service);
                    break;
                case 4:
                    service.SaveToFile();
                    break;
                case 5:
                    service.LoadFromFile();
                    break;
                case 6: // VG: Ta bort
                    RemoveEntry(service);
                    break;
                case 7: // VG: Uppdatera
                    UpdateEntry(service);
                    break;
                case 8:
                    Console.WriteLine("Hej då!");
                    return;
                default:
                    Console.WriteLine("Ogiltigt val.");
                    break;
            }
        }
    }

    static void ShowMenu()
    {
        Console.WriteLine("\n--- 📓 DAGBOK ---");
        Console.WriteLine("1. Skriv ny anteckning");
        Console.WriteLine("2. Lista alla anteckningar");
        Console.WriteLine("3. Sök anteckning på datum");
        Console.WriteLine("4. Spara till fil");
        Console.WriteLine("5. Läs från fil");
        Console.WriteLine("6. Ta bort anteckning (VG)");
        Console.WriteLine("7. Uppdatera anteckning (VG)");
        Console.WriteLine("8. Avsluta");
        Console.Write("Välj: ");
    }

    static void AddNewEntry(DiaryService service)
    {
        Console.Write("Ange datum (åååå-mm-dd): ");
        if (!DateTime.TryParse(Console.ReadLine(), out DateTime date))
        {
            Console.WriteLine("Ogiltigt datum.");
            return;
        }

        Console.Write("Skriv din anteckning: ");
        string text = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(text))
        {
            Console.WriteLine("Anteckningen får inte vara tom.");
            return;
        }

        service.AddEntry(date, text);
        Console.WriteLine("✅ Anteckning tillagd!");
    }

    static void ListAllEntries(DiaryService service)
    {
        if (service.Entries.Count == 0)
        {
            Console.WriteLine("Inga anteckningar.");
            return;
        }
        foreach (var entry in service.Entries)
        {
            Console.WriteLine(entry);
        }
    }

    static void SearchByDate(DiaryService service)
    {
        Console.Write("Sök på datum (åååå-mm-dd): ");
        if (!DateTime.TryParse(Console.ReadLine(), out DateTime date))
        {
            Console.WriteLine("Ogiltigt datum.");
            return;
        }

        var entry = service.FindByDate(date);
        if (entry != null)
        {
            Console.WriteLine($"Hittad: {entry}");
        }
        else
        {
            Console.WriteLine("Ingen anteckning på detta datum.");
        }
    }

    // VG-metoder
    static void RemoveEntry(DiaryService service)
    {
        Console.Write("Ange datum att ta bort (åååå-mm-dd): ");
        if (!DateTime.TryParse(Console.ReadLine(), out DateTime date)) return;
        if (service.RemoveEntry(date))
            Console.WriteLine("✅ Borttagen!");
        else
            Console.WriteLine("Ingen anteckning på detta datum.");
    }

    static void UpdateEntry(DiaryService service)
    {
        Console.Write("Ange datum att uppdatera (åååå-mm-dd): ");
        if (!DateTime.TryParse(Console.ReadLine(), out DateTime date)) return;
        Console.Write("Ny text: ");
        string newText = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(newText)) return;
        if (service.UpdateEntry(date, newText))
            Console.WriteLine("✅ Uppdaterad!");
        else
            Console.WriteLine("Ingen anteckning på detta datum.");
    }
}