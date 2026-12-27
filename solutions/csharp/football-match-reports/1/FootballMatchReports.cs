public static class PlayAnalyzer
{
    public static string AnalyzeOnField(int shirtNum)
    {
        switch (shirtNum)
        {
            case 1:
                return "goalie";
            case 2:
                return "left back";
            case 3:
            case 4:
                return "center back";
            case 5:
                return "right back";
            case 6:
            case 7:
            case 8:
                return "midfielder";
            case 9:
                return "left wing";
            case 10:
                return "striker";
            case 11:
                return "right wing";
                default:
                return "UNKNOWN";
        } 
    }

    public static string AnalyzeOffField(object report)
    {
        switch (report)
        {
            case int:
                return $"There are {(int)report} supporters at the match.";
            case string:
                return (string)report;
            case Foul foul:
                return "The referee deemed a foul.";
            case Injury injury:
                Injury i =(Injury)report;
                return $"Oh no! {i.GetDescription()} Medics are on the field.";
            case Incident:
                return "An incident happened.";
            case Manager manager:
                var m = (Manager)report;
                if(m.Club!=null)
                    return $"{m.Name} ({m.Club})";
                else
                    return $"{m.Name}";
            default:
                return "";
        }
    }
}
