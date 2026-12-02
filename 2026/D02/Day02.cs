namespace Basje.AdventOfCode.Y2026.D02;

public class Day02 : Solution<char[]>
{
    private const string Pattern = "roygbv";

    protected override char[] ParseInput(string input)
    {
        return input
            .PerLine()
            .IgnoreEmptyLines()
            .Single()
            .ToCharArray();
    }

    protected override object SolvePart1(char[] program)
    {
        var distance = 0;
        var currentIndex = 0;

        foreach (var waypoint in program)
        {
            var nextIndex = Pattern.IndexOf(waypoint);
            var stepDistance = (nextIndex - currentIndex) switch
            {
                > 0 => nextIndex - currentIndex,
                _ => nextIndex - currentIndex + Pattern.Length
            };
            distance += stepDistance;
            currentIndex = nextIndex;
        }
        
        return distance;
    }

    protected override object SolvePart2(char[] program)
    {
        Array.Sort(program, (x, y) =>
        {
            return (x, y) switch
            {
                (_, 'r') => 1,
                ('r', _) => -1,
                _ => Pattern.IndexOf(y) - Pattern.IndexOf(x)
            };
        });
        
        var distance = 0;
        var currentIndex = 0;
        
        foreach (var waypoint in program)
        {
            var nextIndex = Pattern.IndexOf(waypoint);
            var stepDistance = (nextIndex - currentIndex) switch
            {
                > 0 => nextIndex - currentIndex,
                _ => nextIndex - currentIndex + Pattern.Length
            };
            distance += stepDistance;
            currentIndex = nextIndex;
        }
        
        return distance;
    }
}
