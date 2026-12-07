using Basje.AdventOfCode.Y2026.D07;

namespace Basje.AdventOfCode.Y2026.Tests;

public static class Day07Tests
{
    [Fact]
    public static void Part1()
    {
        var solution = new Day07();
        const string input = """
                             A is at 10606,13707
                             B is +17,-161 from A
                             C is -91,+60 from D
                             E is at 10379,13888
                             G is +0,-0 from H
                             SHOVEL is between F and C
                             F is at 9960,13817
                             D is between E and B
                             """;

        var answer = solution.SolvePart1(input);

        answer.ShouldBe("10185,13797");
    }
}
