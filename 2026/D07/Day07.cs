using Document = System.Collections.Generic.Dictionary<string, string[]>;

namespace Basje.AdventOfCode.Y2026.D07;

public class Day07 : Solution<Document>
{
    protected override Document ParseInput(string input)
    {
        return input
            .PerLine()
            .IgnoreEmptyLines()
            .Select(line => line.Split(' '))
            .DistinctBy(line => line[0])
            .ToDictionary(line => line[0]);
    }

    private static (int x, int y) FindCoordinate(Document document, string location)
    {
        var instruction =  document[location];

        switch (instruction.Length)
        {
            case 4:
                var coordinates = instruction[3].Split(',').Select(int.Parse).ToArray();
                return (x: coordinates[0], y: coordinates[1]);
            case 5:
                var reference = FindCoordinate(document, instruction[4]);
                var delta = instruction[2].Split(',').Select(int.Parse).ToArray();
                return (x: reference.x + delta[0], y: reference.y + delta[1]);
            case 6:
                var reference1 = FindCoordinate(document, instruction[3]);
                var reference2 = FindCoordinate(document, instruction[5]);
                return (x: (reference1.x + reference2.x) / 2, y: (reference1.y + reference2.y) / 2);
            default:
                throw new NotImplementedException();
        }
    }

    protected override object SolvePart1(Document document)
    {
        var coordinate = FindCoordinate(document, "SHOVEL");
        return $"{coordinate.x},{coordinate.y}";
    }

    protected override object SolvePart2(Document document)
    {
        return "DUMMY";
    }
}
