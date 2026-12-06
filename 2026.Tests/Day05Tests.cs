using Basje.AdventOfCode.Y2026.D05;

namespace Basje.AdventOfCode.Y2026.Tests;

public static class Day05Tests
{
    [Fact]
    public static void Part1()
    {
        var solution = new Day05();
        const string input = """
                             [9] [*9] [/2] [1->9] [oct] [bksp]
                             """;

        var answer = solution.SolvePart1(input);

        answer.ShouldBe(4268);
    }

    [Fact]
    public static void Part2()
    {
        var solution = new Day05();
        const string input = """
                             [9] [*9] [/2] [1->9] [oct] [bksp]
                             """;

        var answer = solution.SolvePart2(input);

        answer.ShouldBe(35332647);
    }
}
