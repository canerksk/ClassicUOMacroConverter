namespace ClassicUOMacroConverter.Models;

public class ClassicUOMacro
{
    public string Name { get; set; } = string.Empty;
    public string Key { get; set; } = string.Empty;
    public string MouseButton { get; set; } = "0";
    public bool WheelScroll { get; set; } = false;
    public bool WheelUp { get; set; } = false;
    public bool Alt { get; set; }
    public bool Ctrl { get; set; }
    public bool Shift { get; set; }
    public List<MacroAction> Actions { get; set; } = new();
}

public class MacroAction
{
    public int Code { get; set; }
    public int SubCode { get; set; }
    public int SubMenuType { get; set; }
    public string? StringValue { get; set; }
}
