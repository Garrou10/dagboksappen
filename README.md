# Dagboksappen

## ▶️ Så här kör du
1. `dotnet run`
2. Välj alternativ i menyn
3. Anteckningar sparas i `diary.json`

## 💬 Exempel på I/O
- **Input**: Datum `2025-09-25`, text `Idag lärde jag mig C#!`
- **Output**: `[2025-09-25] Idag lärde jag mig C#!`

## 🤔 Reflektion
Jag valde `List<DiaryEntry>` som huvuddatastruktur eftersom den är enkel att serialisera till JSON. För snabb sökning använde jag även en `Dictionary<DateTime, DiaryEntry>` – detta ger O(1) uppslag. JSON är lättläst och standard för enkel filhantering. Felhanteringen med `try/catch` säkerställer att appen inte kraschar om filen saknas eller är korrupt. Jag loggar även fel till `error.log` för felsökning. Validering av datum och tom text gör appen robust.