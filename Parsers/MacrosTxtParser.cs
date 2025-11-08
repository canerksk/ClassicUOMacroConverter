using ClassicUO.MacroConverter.Utilities;
using ClassicUOMacroConverter.Models;
using ClassicUOMacroConverter.Utilities;
using System.Text;

namespace ClassicUOMacroConverter.Parsers;


public class MacrosTxtParser
{
    public List<OsiMacro> Parse(string content, List<string> logs)
    {
        var macros = new List<OsiMacro>();
        var lines = content.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

        OsiMacro? currentMacro = null;
        int lineNumber = 0;
        int macroCount = 0;

        logs.Add("═══════════════════════════════════════");
        logs.Add("macros.txt formatı tespit edildi");
        logs.Add("═══════════════════════════════════════\n");

        foreach (var line in lines)
        {
            lineNumber++;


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

                    // The part before the last 3 spaces is the key code
                    var lastThreeSpaceIndex = spaceIndexes[spaceIndexes.Length - 3];
                    var keyCode = line.Substring(0, lastThreeSpaceIndex).ToUpper().Trim();

                    // Modifier keys (macros.txt: Ctrl Shift Alt)
                    var modifiers = line.Substring(lastThreeSpaceIndex + 1).Split(' ');

                    currentMacro = new OsiMacro
                    {
                        RawKey = keyCode,
                        Key = KeyMapper.MapOsiKeyToSDLKeycode(keyCode),
                        Ctrl = modifiers[0] == "1",
                        Shift = modifiers[1] == "1",
                        Alt = modifiers[2] == "1",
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

            // Adding a macro command
            if (currentMacro != null)
            {
                try
                {
                    var commandLine = line.Trim();

                    // Unicode prefix check
                    if (commandLine.StartsWith("+"))
                    {
                        commandLine = Encoding.Unicode.GetString(
                            Encoding.UTF8.GetBytes(commandLine.Substring(1))
                        );
                    }

                    currentMacro.Commands.Add(commandLine);
                    logs.Add($"└─ {commandLine}");
                }
                catch (Exception ex)
                {
                    logs.Add($"Satır {lineNumber} Komut eklenemedi: {ex.Message}");
                }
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
