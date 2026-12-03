using Basje.AdventOfCode.Y2026.D03;

namespace Basje.AdventOfCode.Y2026.Tests;

public static class Day03Tests
{
    [Fact]
    public static void Part1A()
    {
        var solution = new Day03();
        const string input = """
                             #...#
                             .....
                             .....
                             .....
                             #...#
                             """;

        var answer = solution.SolvePart1(input);

        answer.ShouldBe(1);
    }

    [Fact]
    public static void Part1B()
    {
        var solution = new Day03();
        const string input = """
                             .#..#
                             .....
                             .....
                             .#..#
                             .....
                             """;

        var answer = solution.SolvePart1(input);

        answer.ShouldBe(1);
    }

    [Fact]
    public static void Part1C()
    {
        var solution = new Day03();
        const string input = """
                             .....
                             .....
                             .##..
                             .##..
                             .....
                             """;

        var answer = solution.SolvePart1(input);

        answer.ShouldBe(1);
    }

    [Fact]
    public static void Part1D()
    {
        var solution = new Day03();
        const string input = """
                             #.###
                             .##.#
                             ##.##
                             .#.#.
                             .##.#
                             """;

        var answer = solution.SolvePart1(input);

        answer.ShouldBe(1);
    }

    [Fact]
    public static void Part1E()
    {
        var solution = new Day03();
        const string input = """
                             #..#
                             .##.
                             .##.
                             #..#
                             """;

        var answer = solution.SolvePart1(input);

        answer.ShouldBe(2);
    }

    [Fact]
    public static void Part1F()
    {
        var solution = new Day03();
        const string input = """
                             #...#
                             .....
                             ..#.#
                             .....
                             #.#.#
                             """;

        var answer = solution.SolvePart1(input);

        answer.ShouldBe(2);
    }

    [Fact]
    public static void Part1G()
    {
        var solution = new Day03();
        const string input = """
                             #...#..
                             .......
                             ..#...#
                             .......
                             #...#..
                             .......
                             ..#...#
                             """;

        var answer = solution.SolvePart1(input);

        answer.ShouldBe(2);
    }

    [Fact]
    public static void Part1H()
    {
        var solution = new Day03();
        const string input = """
                             .##..
                             .##.#
                             .....
                             #.##.
                             ..##.
                             """;

        var answer = solution.SolvePart1(input);

        answer.ShouldBe(2);
    }


    [Fact]
    public static void Part1I()
    {
        var solution = new Day03();
        const string input = """
                             #.#.#
                             .....
                             #.#.#
                             .....
                             #.#.#
                             """;

        var answer = solution.SolvePart1(input);

        answer.ShouldBe(5);
    }


    [Fact]
    public static void Part1J()
    {
        var solution = new Day03();
        const string input = """
                             #####
                             #####
                             #####
                             #####
                             #####
                             """;

        var answer = solution.SolvePart1(input);

        answer.ShouldBe(30);
    }

    [Fact]
    public static void Part2A()
    {
        var solution = new Day03();
        const string input = """
                             #...#
                             .....
                             .....
                             .....
                             #...#
                             """;

        var answer = solution.SolvePart2(input);

        answer.ShouldBe(1);
    }

    [Fact]
    public static void Part2B()
    {
        var solution = new Day03();
        const string input = """
                             .#...
                             ....#
                             .....
                             #....
                             ...#.
                             """;

        var answer = solution.SolvePart2(input);

        answer.ShouldBe(1);
    }

    [Fact]
    public static void Part2C()
    {
        var solution = new Day03();
        const string input = """
                             ..#..
                             .....
                             #...#
                             .....
                             ..#..
                             """;

        var answer = solution.SolvePart2(input);

        answer.ShouldBe(1);
    }

    [Fact]
    public static void Part2D()
    {
        var solution = new Day03();
        const string input = """
                             ....#..
                             .......
                             #......
                             .......
                             ......#
                             .......
                             ..#....
                             """;

        var answer = solution.SolvePart2(input);

        answer.ShouldBe(1);
    }

    [Fact]
    public static void Part2E()
    {
        var solution = new Day03();
        const string input = """
                             #..#..#
                             .......
                             .......
                             #..#..#
                             .......
                             .......
                             #..#..#
                             """;

        var answer = solution.SolvePart2(input);

        answer.ShouldBe(6);
    }

    [Fact]
    public static void Part2F()
    {
        var solution = new Day03();
        const string input = """
                             ..#....
                             ....#..
                             .#....#
                             ...#...
                             #....#.
                             ..#....
                             ....#..
                             """;

        var answer = solution.SolvePart2(input);

        answer.ShouldBe(6);
    }

    [Fact]
    public static void Part2G()
    {
        var solution = new Day03();
        const string input = """
                             #.###
                             .##.#
                             ##.##
                             .#.#.
                             .##.#
                             """;

        var answer = solution.SolvePart2(input);

        answer.ShouldBe(5);
    }

    [Fact]
    public static void Part2H()
    {
        var solution = new Day03();
        const string input = """
                             #######
                             #######
                             #######
                             #######
                             #######
                             #######
                             #######
                             """;

        var answer = solution.SolvePart2(input);

        answer.ShouldBe(196);
    }
}
