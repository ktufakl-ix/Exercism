using System.Text.RegularExpressions;

public class LogParser
{
    public bool IsValidLine(string text)
    {
        return Regex.IsMatch(text, @"\A\[.*?\]");
    }

    public string[] SplitLogLine(string text)
    {
        return Regex.Split(text, @"<[\^=\-*]+>");
    }

    public int CountQuotedPasswords(string lines)
    {
        string pattern = @""".*password.*""";
        return Regex.Matches(lines, pattern,RegexOptions.IgnoreCase).Count();
    }

    public string RemoveEndOfLineText(string line)
    {
       return  Regex.Replace(line, @"end-of-line\d+", string.Empty);
    }

    public string[] ListLinesWithPasswords(string[] lines)
    {
        List<string> l = new();
        foreach (string item in lines)
        {
            Match r = Regex.Match(item, @"password\w+",RegexOptions.IgnoreCase);
            if (r == Match.Empty)
                l.Add($"--------: {item}");
            else
                l.Add($"{r.Value}: {item}");
            
        }
        return l.ToArray();
    }
}
