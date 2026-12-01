using Basje.AdventOfCode.Y2026.D01;

namespace Basje.AdventOfCode.Y2026.Tests;

public static class Day01Tests
{
    [Fact]
    public static void Part1()
    {
        var solution = new Day01();
        const string input = """
                             57
                             57
                             55
                             57
                             76
                             78
                             57
                             45
                             43
                             78
                             43
                             76
                             43
                             78
                             57
                             45
                             57
                             76
                             43
                             43
                             76
                             """;

        var answer = solution.SolvePart1(input);

        answer.ShouldBe(186276);
    }

    [Fact]
    public static void Part2()
    {
        var solution = new Day01();
        const string input = """
                             57
                             57
                             55
                             57
                             76
                             78
                             57
                             45
                             43
                             78
                             43
                             76
                             43
                             78
                             57
                             45
                             57
                             76
                             43
                             43
                             76
                             """;

        var answer = solution.SolvePart2(input);

        answer.ShouldBe(193050);
    }
}
