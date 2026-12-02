using Basje.AdventOfCode.Y2026.D02;

namespace Basje.AdventOfCode.Y2026.Tests;

public static class Day02Tests
{
    [Fact]
    public static void Part1A()
    {
        var solution = new Day02();
        const string input = """
                             obbvb
                             """;

        var answer = solution.SolvePart1(input);

        answer.ShouldBe(16);
    }
    
    [Fact]
    public static void Part1B()
    {
        var solution = new Day02();
        const string input = """
                             roygbv
                             """;

        var answer = solution.SolvePart1(input);

        answer.ShouldBe(11);
    }
    
    [Fact]
    public static void Part1C()
    {
        var solution = new Day02();
        const string input = """
                             vbgyor
                             """;

        var answer = solution.SolvePart1(input);

        answer.ShouldBe(30);
    }
    
    [Fact]
    public static void Part1D()
    {
        var solution = new Day02();
        const string input = """
                             vvvvvv
                             """;

        var answer = solution.SolvePart1(input);

        answer.ShouldBe(35);
    }

    [Fact]
    public static void Part2A()
    {
        var solution = new Day02();
        const string input = """
                             rybryb
                             """;

        var answer = solution.SolvePart2(input);

        answer.ShouldBe(32);
    }
    [Fact]
    public static void Part2B()
    {
        var solution = new Day02();
        const string input = """
                             vrvbvg
                             """;

        var answer = solution.SolvePart2(input);

        answer.ShouldBe(33);
    }
    [Fact]
    public static void Part2C()
    {
        var solution = new Day02();
        const string input = """
                             groovyyoyo
                             """;

        var answer = solution.SolvePart2(input);

        answer.ShouldBe(55);
    }
    [Fact]
    public static void Part2D()
    {
        var solution = new Day02();
        const string input = """
                             roygbvroygbvroygbv
                             """;

        var answer = solution.SolvePart2(input);

        answer.ShouldBe(103);
    }
}
