using ClassicUO.MacroConverter.Utilities;
using ClassicUOMacroConverter.Models;
using System.Text;
using System.Xml;

namespace ClassicUOMacroConverter.Converters;

public class MacroToXmlConverter
{
    public ConversionResult Convert(List<OsiMacro> osiMacros)
    {
        var result = new ConversionResult();
        var logs = result.Logs;

        logs.Add("\n═══════════════════════════════════════");
        logs.Add("XML Dönüştürme Başlıyor");
        logs.Add("═══════════════════════════════════════\n");

        // Duplicate macro control
        CheckForDuplicateKeys(osiMacros, result);

        int convertedCount = 0;
        foreach (var osiMacro in osiMacros)
        {
            try
            {
                var classicMacro = ConvertMacro(osiMacro, logs);
                if (classicMacro != null)
                {
                    result.Macros.Add(classicMacro);
                    convertedCount++;
                }
            }
            catch (Exception ex)
            {
                result.Errors.Add($"Macro '{osiMacro.RawKey}' dönüştürülemedi: {ex.Message}");
                logs.Add($"HATA: {osiMacro.RawKey} - {ex.Message}");
            }
        }

        logs.Add($"\n{convertedCount}/{osiMacros.Count} macro başarıyla dönüştürüldü");

        // XML create
        if (result.Macros.Count > 0)
        {
            result.XmlOutput = GenerateXml(result.Macros);
            result.Success = result.Errors.Count == 0;
            logs.Add("XML dosyası oluşturuldu");
        }
        else
        {
            result.Success = false;
            result.Errors.Add("Hiçbir macro dönüştürülemedi!");
        }

        logs.Add("═══════════════════════════════════════\n");

        return result;
    }

    private void CheckForDuplicateKeys(List<OsiMacro> macros, ConversionResult result)
    {
        var keyGroups = macros
            .GroupBy(m => $"{m.Key}_{m.Ctrl}_{m.Shift}_{m.Alt}")
            .Where(g => g.Count() > 1)
            .ToList();

        if (keyGroups.Any())
        {
            result.Warnings.Add("UYARI: Aynı tuş kombinasyonuna birden fazla macro atanmış!");
            result.Logs.Add("\nDUPLICATE KEY UYARISI:");

            foreach (var group in keyGroups)
            {
                var first = group.First();
                var modStr = string.Join("+", new[]
                {
                    first.Ctrl ? "Ctrl" : null,
                    first.Shift ? "Shift" : null,
                    first.Alt ? "Alt" : null,
                    first.RawKey
                }.Where(m => m != null));

                result.Warnings.Add($"   • {modStr} - {group.Count()} kez tanımlanmış");
                result.Logs.Add($"   • {modStr} ({group.Count()} kez)");
            }
            result.Logs.Add("");
        }
    }

    private ClassicUOMacro? ConvertMacro(OsiMacro osiMacro, List<string> logs)
    {
        var classicMacro = new ClassicUOMacro
        {
            Name = osiMacro.RawKey,
            Key = osiMacro.Key,
            Ctrl = osiMacro.Ctrl,
            Shift = osiMacro.Shift,
            Alt = osiMacro.Alt
        };

        logs.Add($"Dönüştürülüyor: {osiMacro.RawKey}");

        // Her komutu action'a çevir
        foreach (var command in osiMacro.Commands)
        {
            var actions = ParseCommand(command, logs);
            classicMacro.Actions.AddRange(actions);
        }

        if (classicMacro.Actions.Count > 0)
        {
            logs.Add($"{classicMacro.Actions.Count} action oluşturuldu\n");
            return classicMacro;
        }

        logs.Add($"Hiç action oluşturulamadı\n");
        return null;
    }

    private List<MacroAction> ParseCommand(string command, List<string> logs)
    {
        var actions = new List<MacroAction>();

        var spaceIndex = command.IndexOf(' ');
        if (spaceIndex == -1)
        {
            // Tek kelimelik komut
            return ParseSingleCommand(command, "", logs);
        }

        var commandName = command.Substring(0, spaceIndex);
        var parameters = command.Substring(spaceIndex + 1).Trim();

        return ParseSingleCommand(commandName, parameters, logs);
    }

    private List<MacroAction> ParseSingleCommand(string commandName, string parameters, List<string> logs)
    {
        var actions = new List<MacroAction>();

        // MacroType find
        var macroTypeIndex = Array.IndexOf(MacroDefinitions.MacroTypeNames, commandName);

        if (macroTypeIndex == -1)
        {
            logs.Add($"Bilinmeyen komut: {commandName}");
            return actions;
        }

        MacroAction action;

        // specials
        switch (commandName)
        {
            case "CastSpell":
                action = ParseCastSpell(parameters, logs);
                break;

            case "UseSkill":
                action = ParseUseSkill(parameters, logs);
                break;

            case "Open":
            case "Close":
            case "Minimize":
            case "Maximize":
                action = ParseWindowCommand(commandName, parameters, logs);
                break;

            case "Walk":
                action = ParseWalkCommand(parameters, logs);
                break;

            case "Arm/Disarm":
                action = ParseArmDisarm(parameters, logs);
                break;

            case "InvoreVirture":
                action = ParseInvokeVirtue(parameters, logs);
                break;

            case "SelectNext":
            case "SelectPreveous":
            case "SelectNearest":
                action = ParseSelectCommand(parameters, logs);
                break;

            case "Say":
            case "Emote":
            case "Whisper":
            case "Yell":
                // String param required
                action = new MacroAction
                {
                    Code = macroTypeIndex,
                    SubCode = 0,
                    SubMenuType = 2,
                    StringValue = parameters
                };
                break;

            default:
                // Basic command (no param)
                action = new MacroAction
                {
                    Code = macroTypeIndex,
                    SubCode = 0,
                    SubMenuType = 0
                };
                break;
        }

        if (action != null)
        {
            actions.Add(action);
            logs.Add($"{commandName} (code:{action.Code}, sub:{action.SubCode})");
        }

        return actions;
    }

    private MacroAction ParseCastSpell(string spellName, List<string> logs)
    {
        // Spell isimlerini bul
        var spellIndex = Array.IndexOf(MacroDefinitions.MacroSubTypeNames, spellName);

        if (spellIndex == -1)
        {
            // Boşluksuz dene
            spellIndex = Array.IndexOf(
                MacroDefinitions.MacroSubTypeNames.Select(s => s.Replace(" ", "")).ToArray(),
                spellName.Replace(" ", "")
            );
        }

        return new MacroAction
        {
            Code = 15, // CastSpell
            SubCode = spellIndex != -1 ? spellIndex : 0,
            SubMenuType = 1
        };
    }

    private MacroAction ParseUseSkill(string skillName, List<string> logs)
    {
        var skillIndex = Array.IndexOf(MacroDefinitions.MacroSubTypeNames, skillName);

        if (skillIndex == -1)
        {
            skillIndex = Array.IndexOf(
                MacroDefinitions.MacroSubTypeNames.Select(s => s.Replace(" ", "")).ToArray(),
                skillName.Replace(" ", "")
            );
        }

        return new MacroAction
        {
            Code = 13, // UseSkill
            SubCode = skillIndex != -1 ? skillIndex : 0,
            SubMenuType = 1
        };
    }

    private MacroAction ParseWindowCommand(string commandName, string windowName, List<string> logs)
    {
        var commandCode = Array.IndexOf(MacroDefinitions.MacroTypeNames, commandName);
        var windowIndex = Array.IndexOf(MacroDefinitions.MacroSubTypeNames, windowName);

        if (windowIndex == -1)
        {
            windowIndex = Array.IndexOf(
                MacroDefinitions.MacroSubTypeNames.Select(s => s.Replace(" ", "")).ToArray(),
                windowName.Replace(" ", "")
            );
        }

        return new MacroAction
        {
            Code = commandCode,
            SubCode = windowIndex != -1 ? windowIndex : 0,
            SubMenuType = 1
        };
    }

    private MacroAction ParseWalkCommand(string direction, List<string> logs)
    {
        // Direction mapping
        var directionIndex = direction.ToUpper() switch
        {
            "NW" or "NORTHWEST" or "TOP" => 1,
            "N" or "NORTH" or "TOPRIGHT" => 2,
            "NE" or "NORTHEAST" or "RIGHT" => 3,
            "E" or "EAST" or "BOTTOMRIGHT" => 4,
            "SE" or "SOUTHEAST" or "BOTTOM" => 5,
            "S" or "SOUTH" or "BOTTOMLEFT" => 6,
            "SW" or "SOUTHWEST" or "LEFT" => 7,
            "W" or "WEST" or "TOPLEFT" => 8,
            _ => 0
        };

        return new MacroAction
        {
            Code = 5, // Walk
            SubCode = directionIndex,
            SubMenuType = 1
        };
    }

    private MacroAction ParseArmDisarm(string hand, List<string> logs)
    {
        var handIndex = hand.ToUpper() switch
        {
            "LEFT" or "LEFTHAND" => 57,
            "RIGHT" or "RIGHTHAND" => 58,
            _ => 57
        };

        return new MacroAction
        {
            Code = 24, // Arm/Disarm
            SubCode = handIndex,
            SubMenuType = 1
        };
    }

    private MacroAction ParseInvokeVirtue(string virtue, List<string> logs)
    {
        var virtueIndex = virtue.ToUpper() switch
        {
            "HONOR" => 59,
            "SACRIFICE" => 60,
            "VALOR" => 61,
            _ => 59
        };

        return new MacroAction
        {
            Code = 47, // InvoreVirture
            SubCode = virtueIndex,
            SubMenuType = 1
        };
    }

    private MacroAction ParseSelectCommand(string target, List<string> logs)
    {
        var targetIndex = target.ToUpper() switch
        {
            "HOSTILE" => 126,
            "PARTY" => 127,
            "FOLLOWER" => 128,
            "OBJECT" => 129,
            "MOBILE" => 130,
            _ => 126
        };

        var commandIndex = Array.IndexOf(MacroDefinitions.MacroTypeNames, "SelectNext");

        return new MacroAction
        {
            Code = commandIndex,
            SubCode = targetIndex,
            SubMenuType = 1
        };
    }

    private string GenerateXml(List<ClassicUOMacro> macros)
    {
        using var ms = new MemoryStream();

        using (var xml = new XmlTextWriter(ms, new UTF8Encoding(false))
        {
            Formatting = Formatting.Indented,
            IndentChar = '\t',
            Indentation = 1
        })
        {
            xml.WriteStartDocument(true);
            xml.WriteStartElement("macros");

            foreach (var macro in macros)
            {
                Save(xml, macro);
            }

            xml.WriteEndElement();
            xml.WriteEndDocument();
        } 
        return Encoding.UTF8.GetString(ms.ToArray());
    }

    private void Save(XmlTextWriter writer, ClassicUOMacro macro)
    {
        writer.WriteStartElement("macro");
        writer.WriteAttributeString("name", macro.Name);
        writer.WriteAttributeString("key", macro.Key);
        writer.WriteAttributeString("mousebutton", macro.MouseButton);
        writer.WriteAttributeString("wheelscroll", macro.WheelScroll.ToString());
        writer.WriteAttributeString("wheelup", macro.WheelUp.ToString());
        writer.WriteAttributeString("alt", macro.Alt.ToString());
        writer.WriteAttributeString("ctrl", macro.Ctrl.ToString());
        writer.WriteAttributeString("shift", macro.Shift.ToString());

        writer.WriteStartElement("actions");

        foreach (var action in macro.Actions)
        {
            writer.WriteStartElement("action");
            writer.WriteAttributeString("code", action.Code.ToString());
            writer.WriteAttributeString("subcode", action.SubCode.ToString());
            writer.WriteAttributeString("submenutype", action.SubMenuType.ToString());

            if (!string.IsNullOrEmpty(action.StringValue))
            {
                writer.WriteAttributeString("text", action.StringValue);
            }

            writer.WriteEndElement(); // action
        }

        writer.WriteEndElement(); // actions
        writer.WriteEndElement(); // macro
    }


    private string GenerateXmlTest(List<ClassicUOMacro> macros)
    {
        var settings = new XmlWriterSettings
        {
            Indent = true,
            IndentChars = "\t",
            Encoding = Encoding.UTF8,
        };

        var stringWriter = new StringWriter();
        var writer = XmlWriter.Create(stringWriter, settings);

        writer.WriteStartDocument(true);
        writer.WriteStartElement("macros");

        foreach (var macro in macros)
        {
            writer.WriteStartElement("macro");
            writer.WriteAttributeString("name", macro.Name);
            writer.WriteAttributeString("key", macro.Key);
            writer.WriteAttributeString("mousebutton", macro.MouseButton);
            writer.WriteAttributeString("wheelscroll", macro.WheelScroll.ToString());
            writer.WriteAttributeString("wheelup", macro.WheelUp.ToString());
            writer.WriteAttributeString("alt", macro.Alt.ToString());
            writer.WriteAttributeString("ctrl", macro.Ctrl.ToString());
            writer.WriteAttributeString("shift", macro.Shift.ToString());

            writer.WriteStartElement("actions");

            foreach (var action in macro.Actions)
            {
                writer.WriteStartElement("action");
                writer.WriteAttributeString("code", action.Code.ToString());
                writer.WriteAttributeString("subcode", action.SubCode.ToString());
                writer.WriteAttributeString("submenutype", action.SubMenuType.ToString());

                if (!string.IsNullOrEmpty(action.StringValue))
                {
                    writer.WriteAttributeString("text", action.StringValue.ToString());
                    //writer.WriteString(action.StringValue);
                }

                writer.WriteEndElement(); // action
            }

            writer.WriteEndElement(); // actions
            writer.WriteEndElement(); // macro
        }

        writer.WriteEndElement(); // macros
        writer.WriteEndDocument();

        // CRITICAL: Flush ve Close
        //writer.Flush();
        //writer.Close();

        return stringWriter.ToString();
    }
}