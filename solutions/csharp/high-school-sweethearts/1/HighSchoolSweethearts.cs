using System.Globalization;

public static class HighSchoolSweethearts
{
    public static string DisplaySingleLine(string studentA, string studentB)
    {
        //return string.Format("{0}",$"{studentA}♡{studentB}".pad);
        const int halfWidth = 30;
        string left = (studentA + " ").PadLeft(halfWidth);
        string right = (" " + studentB).PadRight(halfWidth);

        return left + "♡" + right;
    }

    public static string DisplayBanner(string studentA, string studentB)
    {
        return
            @"
     ******       ******
   **      **   **      **
 **         ** **         **
**            *            **
**                         **
**     L. G.  +  P. R.     **
 **                       **
   **                   **
     **               **
       **           **
         **       **
           **   **
             ***
              *
";


    }

    public static string DisplayGermanExchangeStudents(string studentA
        , string studentB, DateTime start, float hours)
    {
        return $"{studentA} and {studentB} have been dating since {start.ToString("dd.MM.yyyy")} - that's {{{hours.ToString("N2",new CultureInfo("de-DE"))}}} hours";
    }
}
