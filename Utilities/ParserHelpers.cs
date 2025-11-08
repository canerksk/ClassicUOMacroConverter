namespace ClassicUOMacroConverter.Utilities;

public static class ParserHelpers
{
    public static int[] AllIndexesOf(string str, string value)
    {
        if (string.IsNullOrEmpty(value))
            return Array.Empty<int>();

        List<int> indexes = new();
        int index = 0;

        while ((index = str.IndexOf(value, index)) != -1)
        {
            indexes.Add(index);
            index += value.Length;
        }

        return indexes.ToArray();
    }
}
