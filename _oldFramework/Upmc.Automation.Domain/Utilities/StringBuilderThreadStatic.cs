namespace Upmc.Automation.Domain.Utilities;

internal static class StringBuilderThreadStatic
{
    [ThreadStatic]
    static StringBuilder _cache;

    public static StringBuilder Allocate()
    {
        var ret = _cache;

        if (ret is null)
        {
            return new StringBuilder();
        }

        ret.Length = 0;
        _cache = null; //don't re-issue cached instance until it's freed
        return ret;
    }

    public static void Free(StringBuilder sb)
    {
        _cache = sb;
    }

    public static string ReturnAndFree(StringBuilder sb)
    {
        var ret = sb.ToString();
        _cache = sb;
        return ret;
    }
}