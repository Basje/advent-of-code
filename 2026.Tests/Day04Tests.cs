using Basje.AdventOfCode.Y2026.D04;

namespace Basje.AdventOfCode.Y2026.Tests;

public static class Day04Tests
{
    [Fact]
    public static void Part1A()
    {
        var solution = new Day04();
        const string input = """
                             rgbrgbrgbr
                             """;

        var answer = solution.SolvePart1(input);

        answer.ShouldBe(3);
    }

    [Fact]
    public static void Part1B()
    {
        var solution = new Day04();
        const string input = """
                             ?rv
                             """;

        var answer = solution.SolvePart1(input);

        answer.ShouldBe(2);
    }

    [Fact]
    public static void Part1C()
    {
        var solution = new Day04();
        const string input = """
                             o??v???y
                             """;

        var answer = solution.SolvePart1(input);

        answer.ShouldBe(5);
    }

    [Fact]
    public static void Part1D()
    {
        var solution = new Day04();
        const string input = """
                             ??bg?v??
                             """;

        var answer = solution.SolvePart1(input);

        answer.ShouldBe(4);
    }

    [Fact]
    public static void Part1E()
    {
        var solution = new Day04();
        const string input = """
                             ??b?????
                             """;

        var answer = solution.SolvePart1(input);

        answer.ShouldBe(1);
    }

    [Fact]
    public static void Part1F()
    {
        var solution = new Day04();
        const string input = """
                             ???
                             """;

        var answer = solution.SolvePart1(input);

        answer.ShouldBe(1);
    }

    [Fact]
    public static void Part1G()
    {
        var solution = new Day04();
        const string input = """
                             rgbrgbrgbr
                             ?rv
                             o??v???y
                             ??bg?v??
                             ??b?????
                             ???
                             """;

        var answer = solution.SolvePart1(input);

        answer.ShouldBe(16);
    }

    [Fact]
    public static void Part2()
    {
        var solution = new Day04();
        const string input = """
                             rro??
                             ?g
                             ?g???
                             ??r?????
                             ??g?
                             ??
                             yy?v?o
                             ???v
                             b?g??
                             ?y??v?or
                             ????r?o
                             ??
                             ?????
                             ?r??v?r
                             """;

        var answer = solution.SolvePart2(input);

        answer.ShouldBe(16);
    }
}
