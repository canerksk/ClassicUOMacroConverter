namespace ClassicUOMacroConverter.Models;

public class ConversionResult
{
    public bool Success { get; set; }
    public List<ClassicUOMacro> Macros { get; set; } = new();
    public List<string> Logs { get; set; } = new();
    public List<string> Errors { get; set; } = new();
    public List<string> Warnings { get; set; } = new();
    public string XmlOutput { get; set; } = string.Empty;
}
