namespace Basje.AdventOfCode.Y2026.D01;

public class Day01 : Solution<List<int>>
{
    protected override List<int> ParseInput(string input)
    {
        return input
            .PerLine()
            .IgnoreEmptyLines()
            .Select(int.Parse)
            .ToList();
    }

    protected override object SolvePart1(List<int> list)
    {
        return list
            .GroupBy(x => x)
            .OrderByDescending(x => x.Count())
            .Take(3)
            .Aggregate(1, (x, y) => x * y.Key);
    }

    protected override object SolvePart2(List<int> list)
    {
        return list
            .GroupBy(x => x)
            .OrderBy(x => x.Count())
            .Take(3)
            .Aggregate(1, (x, y) => x * y.Key);    
    }
}
