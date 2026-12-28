namespace Clicket.Core;

/// <summary>Checks how deep a JSON text nests before the recursive serializer reads it.</summary>
public static class JsonDepth
{
    /// <summary>Far above the 7 levels a macro library has: its steps are a flat list, however deep the loops go.</summary>
    public const int Max = 64;

    public static bool IsWithin(byte[] utf8, int max = Max)
    {
        var depth = 0;
        var text = false;
        for (var i = 0; i < utf8.Length; i++)
        {
            var b = utf8[i];
            if (text)
            {
                if (b == '\\') i++;
                else if (b == '"') text = false;
            }
            else if (b == '"') text = true;
            else if (b == '{' || b == '[')
            {
                if (++depth > max) return false;
            }
            else if (b == '}' || b == ']') depth--;
        }
        return true;
    }
}
