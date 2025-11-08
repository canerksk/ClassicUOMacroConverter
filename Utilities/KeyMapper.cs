using SDL3;

namespace ClassicUO.MacroConverter.Utilities;
public static class KeyMapper
{
    public static string MapOsiKeyToSDLKeycode(string osiKey)
    {
        var upperKey = osiKey.ToUpper();

        SDL.SDL_Keycode keycode;
        if (upperKey == "ESC")
            keycode = SDL.SDL_Keycode.SDLK_ESCAPE;
        else if (upperKey == "BACKSPACE")
            keycode = SDL.SDL_Keycode.SDLK_BACKSPACE;
        else if (upperKey == "TAB")
            keycode = SDL.SDL_Keycode.SDLK_TAB;
        else if (upperKey == "ENTER" || upperKey == "RETURN")
            keycode = SDL.SDL_Keycode.SDLK_RETURN;
        else if (upperKey == "CTRL")
            keycode = SDL.SDL_Keycode.SDLK_LCTRL;
        else if (upperKey == "ALT")
            keycode = SDL.SDL_Keycode.SDLK_LALT;
        else if (upperKey == "SHIFT")
            keycode = SDL.SDL_Keycode.SDLK_LSHIFT;
        else if (upperKey == "SPACE")
            keycode = SDL.SDL_Keycode.SDLK_SPACE;
        else if (upperKey == "CAPS LOCK" || upperKey == "CAPSLOCK")
            keycode = SDL.SDL_Keycode.SDLK_CAPSLOCK;

        // Function keys
        else if (upperKey == "F1")
            keycode = SDL.SDL_Keycode.SDLK_F1;
        else if (upperKey == "F2")
            keycode = SDL.SDL_Keycode.SDLK_F2;
        else if (upperKey == "F3")
            keycode = SDL.SDL_Keycode.SDLK_F3;
        else if (upperKey == "F4")
            keycode = SDL.SDL_Keycode.SDLK_F4;
        else if (upperKey == "F5")
            keycode = SDL.SDL_Keycode.SDLK_F5;
        else if (upperKey == "F6")
            keycode = SDL.SDL_Keycode.SDLK_F6;
        else if (upperKey == "F7")
            keycode = SDL.SDL_Keycode.SDLK_F7;
        else if (upperKey == "F8")
            keycode = SDL.SDL_Keycode.SDLK_F8;
        else if (upperKey == "F9")
            keycode = SDL.SDL_Keycode.SDLK_F9;
        else if (upperKey == "F10")
            keycode = SDL.SDL_Keycode.SDLK_F10;
        else if (upperKey == "F11")
            keycode = SDL.SDL_Keycode.SDLK_F11;
        else if (upperKey == "F12")
            keycode = SDL.SDL_Keycode.SDLK_F12;

        else if (upperKey == "PAUSE")
            keycode = SDL.SDL_Keycode.SDLK_PAUSE;
        else if (upperKey == "SCROLL LOCK" || upperKey == "SCROLLLOCK")
            keycode = SDL.SDL_Keycode.SDLK_SCROLLLOCK;

        // Numpad
        else if (upperKey == "NUM 0" || upperKey == "NUMPAD0")
            keycode = SDL.SDL_Keycode.SDLK_KP_0;
        else if (upperKey == "NUM 1" || upperKey == "NUMPAD1")
            keycode = SDL.SDL_Keycode.SDLK_KP_1;
        else if (upperKey == "NUM 2" || upperKey == "NUMPAD2")
            keycode = SDL.SDL_Keycode.SDLK_KP_2;
        else if (upperKey == "NUM 3" || upperKey == "NUMPAD3")
            keycode = SDL.SDL_Keycode.SDLK_KP_3;
        else if (upperKey == "NUM 4" || upperKey == "NUMPAD4")
            keycode = SDL.SDL_Keycode.SDLK_KP_4;
        else if (upperKey == "NUM 5" || upperKey == "NUMPAD5")
            keycode = SDL.SDL_Keycode.SDLK_KP_5;
        else if (upperKey == "NUM 6" || upperKey == "NUMPAD6")
            keycode = SDL.SDL_Keycode.SDLK_KP_6;
        else if (upperKey == "NUM 7" || upperKey == "NUMPAD7")
            keycode = SDL.SDL_Keycode.SDLK_KP_7;
        else if (upperKey == "NUM 8" || upperKey == "NUMPAD8")
            keycode = SDL.SDL_Keycode.SDLK_KP_8;
        else if (upperKey == "NUM 9" || upperKey == "NUMPAD9")
            keycode = SDL.SDL_Keycode.SDLK_KP_9;
        else if (upperKey == "NUM *" || upperKey == "MULTIPLY")
            keycode = SDL.SDL_Keycode.SDLK_KP_MULTIPLY;
        else if (upperKey == "NUM -" || upperKey == "SUBTRACT")
            keycode = SDL.SDL_Keycode.SDLK_KP_MINUS;
        else if (upperKey == "NUM +" || upperKey == "ADD")
            keycode = SDL.SDL_Keycode.SDLK_KP_PLUS;
        else if (upperKey == "NUM DEL" || upperKey == "DECIMAL")
            keycode = SDL.SDL_Keycode.SDLK_KP_PERIOD;
        else if (upperKey == "NUM ENTER")
            keycode = SDL.SDL_Keycode.SDLK_KP_ENTER;

        // Arrow keys
        else if (upperKey == "UP" || upperKey == "UPARROW")
            keycode = SDL.SDL_Keycode.SDLK_UP;
        else if (upperKey == "DOWN" || upperKey == "DOWNARROW")
            keycode = SDL.SDL_Keycode.SDLK_DOWN;
        else if (upperKey == "LEFT" || upperKey == "LEFTARROW")
            keycode = SDL.SDL_Keycode.SDLK_LEFT;
        else if (upperKey == "RIGHT" || upperKey == "RIGHTARROW")
            keycode = SDL.SDL_Keycode.SDLK_RIGHT;

        // Navigation keys
        else if (upperKey == "INSERT")
            keycode = SDL.SDL_Keycode.SDLK_INSERT;
        else if (upperKey == "DELETE" || upperKey == "DEL")
            keycode = SDL.SDL_Keycode.SDLK_DELETE;
        else if (upperKey == "HOME")
            keycode = SDL.SDL_Keycode.SDLK_HOME;
        else if (upperKey == "END")
            keycode = SDL.SDL_Keycode.SDLK_END;
        else if (upperKey == "PAGEUP" || upperKey == "PAGE UP" || upperKey == "PGUP")
            keycode = SDL.SDL_Keycode.SDLK_PAGEUP;
        else if (upperKey == "PAGEDOWN" || upperKey == "PAGE DOWN" || upperKey == "PGDN")
            keycode = SDL.SDL_Keycode.SDLK_PAGEDOWN;

        // Number keys (0-9)
        else if (upperKey == "0")
            keycode = SDL.SDL_Keycode.SDLK_0;
        else if (upperKey == "1")
            keycode = SDL.SDL_Keycode.SDLK_1;
        else if (upperKey == "2")
            keycode = SDL.SDL_Keycode.SDLK_2;
        else if (upperKey == "3")
            keycode = SDL.SDL_Keycode.SDLK_3;
        else if (upperKey == "4")
            keycode = SDL.SDL_Keycode.SDLK_4;
        else if (upperKey == "5")
            keycode = SDL.SDL_Keycode.SDLK_5;
        else if (upperKey == "6")
            keycode = SDL.SDL_Keycode.SDLK_6;
        else if (upperKey == "7")
            keycode = SDL.SDL_Keycode.SDLK_7;
        else if (upperKey == "8")
            keycode = SDL.SDL_Keycode.SDLK_8;
        else if (upperKey == "9")
            keycode = SDL.SDL_Keycode.SDLK_9;

        // Letter keys (A-Z)
        else if (upperKey.Length == 1 && char.IsLetter(upperKey[0]))
        {
            char c = char.ToLower(upperKey[0]);
            keycode = (SDL.SDL_Keycode)c;
        }
        else
        {
            keycode = SDL.SDL_Keycode.SDLK_UNKNOWN;
        }
        return ((int)keycode).ToString();
    }

    public static string MapOsiKeyToVirtualKey(string osiKey)
    {
        return MapOsiKeyToSDLKeycode(osiKey);
    }

    public static string GetKeyName(string keycodeStr)
    {
        if (!int.TryParse(keycodeStr, out var keycodeInt))
            return keycodeStr;

        var keycode = (SDL.SDL_Keycode)keycodeInt;

        string? name = SDL.SDL_GetKeyName((uint)keycode);
        if (!string.IsNullOrEmpty(name))
        {
            return name;
        }

        // Fallback - Manuel mapping
        return keycode switch
        {
            SDL.SDL_Keycode.SDLK_ESCAPE => "ESC",
            SDL.SDL_Keycode.SDLK_BACKSPACE => "BACKSPACE",
            SDL.SDL_Keycode.SDLK_TAB => "TAB",
            SDL.SDL_Keycode.SDLK_RETURN => "ENTER",
            SDL.SDL_Keycode.SDLK_SPACE => "SPACE",
            SDL.SDL_Keycode.SDLK_DELETE => "DELETE",
            SDL.SDL_Keycode.SDLK_F1 => "F1",
            SDL.SDL_Keycode.SDLK_F2 => "F2",
            SDL.SDL_Keycode.SDLK_F3 => "F3",
            SDL.SDL_Keycode.SDLK_F4 => "F4",
            SDL.SDL_Keycode.SDLK_F5 => "F5",
            SDL.SDL_Keycode.SDLK_F6 => "F6",
            SDL.SDL_Keycode.SDLK_F7 => "F7",
            SDL.SDL_Keycode.SDLK_F8 => "F8",
            SDL.SDL_Keycode.SDLK_F9 => "F9",
            SDL.SDL_Keycode.SDLK_F10 => "F10",
            SDL.SDL_Keycode.SDLK_F11 => "F11",
            SDL.SDL_Keycode.SDLK_F12 => "F12",
            SDL.SDL_Keycode.SDLK_UP => "UP",
            SDL.SDL_Keycode.SDLK_DOWN => "DOWN",
            SDL.SDL_Keycode.SDLK_LEFT => "LEFT",
            SDL.SDL_Keycode.SDLK_RIGHT => "RIGHT",
            SDL.SDL_Keycode.SDLK_HOME => "HOME",
            SDL.SDL_Keycode.SDLK_END => "END",
            SDL.SDL_Keycode.SDLK_PAGEUP => "PAGE UP",
            SDL.SDL_Keycode.SDLK_PAGEDOWN => "PAGE DOWN",
            _ => keycodeStr
        };
    }


    public static Dictionary<string, SDL.SDL_Keycode> GetAllSupportedKeys()
    {
        return new Dictionary<string, SDL.SDL_Keycode>
        {
            // Function Keys
            ["F1"] = SDL.SDL_Keycode.SDLK_F1,
            ["F2"] = SDL.SDL_Keycode.SDLK_F2,
            ["F3"] = SDL.SDL_Keycode.SDLK_F3,
            ["F4"] = SDL.SDL_Keycode.SDLK_F4,
            ["F5"] = SDL.SDL_Keycode.SDLK_F5,
            ["F6"] = SDL.SDL_Keycode.SDLK_F6,
            ["F7"] = SDL.SDL_Keycode.SDLK_F7,
            ["F8"] = SDL.SDL_Keycode.SDLK_F8,
            ["F9"] = SDL.SDL_Keycode.SDLK_F9,
            ["F10"] = SDL.SDL_Keycode.SDLK_F10,
            ["F11"] = SDL.SDL_Keycode.SDLK_F11,
            ["F12"] = SDL.SDL_Keycode.SDLK_F12,

            // Special Keys
            ["ESC"] = SDL.SDL_Keycode.SDLK_ESCAPE,
            ["TAB"] = SDL.SDL_Keycode.SDLK_TAB,
            ["SPACE"] = SDL.SDL_Keycode.SDLK_SPACE,
            ["ENTER"] = SDL.SDL_Keycode.SDLK_RETURN,
            ["BACKSPACE"] = SDL.SDL_Keycode.SDLK_BACKSPACE,

            // Arrow Keys
            ["UP"] = SDL.SDL_Keycode.SDLK_UP,
            ["DOWN"] = SDL.SDL_Keycode.SDLK_DOWN,
            ["LEFT"] = SDL.SDL_Keycode.SDLK_LEFT,
            ["RIGHT"] = SDL.SDL_Keycode.SDLK_RIGHT,

            // Numbers
            ["0"] = SDL.SDL_Keycode.SDLK_0,
            ["1"] = SDL.SDL_Keycode.SDLK_1,
            ["2"] = SDL.SDL_Keycode.SDLK_2,
            ["3"] = SDL.SDL_Keycode.SDLK_3,
            ["4"] = SDL.SDL_Keycode.SDLK_4,
            ["5"] = SDL.SDL_Keycode.SDLK_5,
            ["6"] = SDL.SDL_Keycode.SDLK_6,
            ["7"] = SDL.SDL_Keycode.SDLK_7,
            ["8"] = SDL.SDL_Keycode.SDLK_8,
            ["9"] = SDL.SDL_Keycode.SDLK_9,
        };
    }
}