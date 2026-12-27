using System.Diagnostics.CodeAnalysis;

public struct Coord
{
    public Coord(ushort x, ushort y)
    {
        X = x;
        Y = y;
    }

    public ushort X { get; }
    public ushort Y { get; }
}

public struct Plot
{
    public Plot(Coord c1, Coord c2, Coord c3, Coord c4)
    {
        C1 = c1;
        C2 = c2;
        C3 = c3;
        C4 = c4;

    }
    public Coord C1;
    public Coord C2;
    public Coord C3;
    public Coord C4;
    public override bool Equals([NotNullWhen(true)] object? obj)
    {
        if(obj is Plot plot)
        {
            return C1.Equals(plot.C1) && C2.Equals(plot.C2) && C3.Equals(plot.C3) && C4.Equals(plot.C4);
        }
        return false;
    }
}


public class ClaimsHandler
{
    private List<Plot> claimed = new List<Plot>();
    private Plot _latestclaimed;
    public void StakeClaim(Plot plot)
    {
        if (!IsClaimStaked(plot))
        {
            claimed.Add(plot);
            _latestclaimed = plot;
        }
    }
    public bool IsClaimStaked(Plot plot)
    {
        return claimed.Contains(plot);
    }

    public bool IsLastClaim(Plot plot)
    {
        return _latestclaimed.Equals(plot);
    }

    public Plot GetClaimWithLongestSide()
    {
        Plot longestPlot = claimed[0];
        double _longestSide = 0;
        foreach (var plot in claimed)
        {
            //四个边长
            var side1 = Math.Sqrt(Math.Pow(Math.Abs(plot.C1.X- plot.C2.X),2)+Math.Pow(Math.Abs(plot.C1.Y - plot.C2.Y), 2));
            var side2 = Math.Sqrt(Math.Pow(Math.Abs(plot.C2.X - plot.C3.X), 2) + Math.Pow(Math.Abs(plot.C2.Y - plot.C3.Y), 2));
            var side3 = Math.Sqrt(Math.Pow(Math.Abs(plot.C3.X - plot.C4.X), 2) + Math.Pow(Math.Abs(plot.C3.Y - plot.C4.Y), 2));
            var side4 = Math.Sqrt(Math.Pow(Math.Abs(plot.C4.X - plot.C1.X), 2) + Math.Pow(Math.Abs(plot.C4.Y - plot.C1.Y), 2));
            double currentLongestSide = Math.Max(Math.Max(side1, side2), Math.Max(side3, side4));
            if(currentLongestSide>_longestSide)
            {
                _longestSide = currentLongestSide;
                longestPlot = plot;
            }
        }
        return longestPlot;
    }
}
