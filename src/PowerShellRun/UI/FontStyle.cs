using System;
using System.Text;
namespace PowerShellRun;

[Flags]
public enum FontStyle
{
    Default = 0,
    Bold = 1 << 0,
    Underline = 1 << 1,
    // Swaps foreground and background colors.
    Negative = 1 << 2,
    Dim = 1 << 3,
    Italic = 1 << 4,
    Blink = 1 << 5,
    Strikethrough = 1 << 6,
}

internal static class FontStyleTable
{
    private static string[] _escapeCodes;

    static FontStyleTable()
    {
        int bitCount = Enum.GetValues(typeof(FontStyle)).Length - 1;
        int combinationCount = 1 << bitCount;

        string[] bitCodes = new string[bitCount];
        bitCodes[0] = "\x1b[1m"; // Bold
        bitCodes[1] = "\x1b[4m"; // Underline
        bitCodes[2] = "\x1b[7m"; // Negative
        bitCodes[3] = "\x1b[2m"; // Dim
        bitCodes[4] = "\x1b[3m"; // Italic
        bitCodes[5] = "\x1b[5m"; // Blink
        bitCodes[6] = "\x1b[9m"; // Strikethrough

        _escapeCodes = new string[combinationCount];
        _escapeCodes[(int)FontStyle.Default] = "\x1b[22m\x1b[23m\x1b[24m\x1b[25m\x1b[27m\x1b[29m";

        StringBuilder builder = new();
        for (int i = 1; i < combinationCount; ++i)
        {
            builder.Clear();
            for (int bit = 0; bit < bitCount; ++bit)
            {
                if ((i & (1 << bit)) != 0)
                {
                    builder.Append(bitCodes[bit]);
                }
            }
            _escapeCodes[i] = builder.ToString();
        }
    }

    public static string GetEscapeCode(FontStyle style)
    {
        return _escapeCodes[(int)style];
    }
}
