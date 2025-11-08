namespace ClassicUOMacroConverter.Models;

public class OsiMacro
{
    public string RawKey { get; set; } = string.Empty;
    public string Key { get; set; } = string.Empty; // SDL Keycode
    public bool Ctrl { get; set; }
    public bool Shift { get; set; }
    public bool Alt { get; set; }
    public List<string> Commands { get; set; } = new();
    public int LineNumber { get; set; } // Hata raporlama için
}
