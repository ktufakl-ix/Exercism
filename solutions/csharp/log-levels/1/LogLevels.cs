using System.Text.RegularExpressions;
static class LogLine
{
    public static string Message(string logLine)
    {
        return Regex.Replace(logLine, @"\[.*\]:", string.Empty).Trim();
    }

    public static string LogLevel(string logLine)
    {
        Match match = Regex.Match(logLine, @"\[(.*?)\]");
        if(match.Success)
        {
            return match.Groups[1].Value.ToLower();
        }
        else
        {
            return string.Empty;
        }
    }

    public static string Reformat(string logLine)
    {
        return $"{Message(logLine)} ({LogLevel(logLine)})";
    }
}
