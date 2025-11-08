using ClassicUO.MacroConverter.Utilities;
using ClassicUOMacroConverter.Models;
using ClassicUOMacroConverter.Utilities;

public class Macros2dTxtParser
{
    public List<OsiMacro> Parse(string content, List<string> logs)
    {
        var macros = new List<OsiMacro>();
        var lines = content.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

        OsiMacro? currentMacro = null;
        int lineNumber = 0;
        int macroCount = 0;

        logs.Add("═══════════════════════════════════════");
        logs.Add("macros2d.txt formatı tespit edildi");
        logs.Add("═══════════════════════════════════════\n");

        foreach (var line in lines)
        {
            lineNumber++;

            // Macro bitişi
            if (line.StartsWith("#"))
            {
                if (currentMacro != null)
                {
                    macros.Add(currentMacro);
                    macroCount++;
                    logs.Add($"Macro #{macroCount} tamamlandı: {currentMacro.RawKey} ({currentMacro.Commands.Count} komut)\n");
                }
                currentMacro = null;
                continue;
            }

            // Yeni macro başlangıcı
            if (currentMacro == null)
            {
                try
                {
                    var spaceIndexes = ParserHelpers.AllIndexesOf(line, " ");

                    if (spaceIndexes.Length < 3)
                    {
                        logs.Add($"Satır {lineNumber}: Geçersiz format, atlandı");
                        continue;
                    }

                    // macros.txt'ye benzer: son 3 space öncesi key
                    var lastThreeSpaceIndex = spaceIndexes[spaceIndexes.Length - 3];

                    var keyCode = line.Substring(0, lastThreeSpaceIndex)
                                     .ToUpper()
                                     .Trim();

                    // macros2d: Alt Ctrl Shift
                    var modifiers = line.Substring(lastThreeSpaceIndex + 1)
                                        .Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                    if (modifiers.Length < 3)
                    {
                        logs.Add($"Satır {lineNumber}: Modifier sayısı yetersiz, atlandı");
                        continue;
                    }

                    currentMacro = new OsiMacro
                    {
                        RawKey = keyCode,
                        Key = KeyMapper.MapOsiKeyToSDLKeycode(keyCode),
                        Alt = modifiers[0] == "1",
                        Ctrl = modifiers[1] == "1",
                        Shift = modifiers[2] == "1",
                        LineNumber = lineNumber
                    };

                    var modStr = string.Join("+", new[]
                    {
                        currentMacro.Ctrl ? "Ctrl" : null,
                        currentMacro.Shift ? "Shift" : null,
                        currentMacro.Alt ? "Alt" : null,
                        keyCode
                    }.Where(m => m != null));

                    logs.Add($"Macro başladı: {modStr}");
                }
                catch (Exception ex)
                {
                    logs.Add($"Satır {lineNumber} HATA: {ex.Message}");
                }
                continue;
            }

            // Macro komutu ekleme
            try
            {
                var commandLine = line.Trim();

                // Unicode/boşluklu format
                if (commandLine.StartsWith("+"))
                {
                    commandLine = commandLine.Substring(1);

                    var parts = commandLine.Split(new[] { "   " }, StringSplitOptions.None);

                    var cleanedParts = parts
                        .Select(p => p.Replace(" ", ""))
                        .Where(p => !string.IsNullOrEmpty(p));

                    commandLine = string.Join(" ", cleanedParts); // Örn: "Open Status"
                }

                currentMacro.Commands.Add(commandLine);
                logs.Add($"└─ {commandLine}");
            }
            catch (Exception ex)
            {
                logs.Add($"Satır {lineNumber} Komut eklenemedi: {ex.Message}");
            }
        }

        // Son macro
        if (currentMacro != null)
        {
            macros.Add(currentMacro);
            macroCount++;
            logs.Add($"Macro #{macroCount} tamamlandı: {currentMacro.RawKey}\n");
        }

        logs.Add("═══════════════════════════════════════");
        logs.Add($"Toplam {macros.Count} macro parse edildi!");
        logs.Add("═══════════════════════════════════════");

        return macros;
    }
}
