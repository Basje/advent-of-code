namespace Basje.AdventOfCode.Y2026.D03;

public class Day03 : Solution<char[][]>
{
    protected override char[][] ParseInput(string input)
    {
        return input
            .PerLine()
            .IgnoreEmptyLines()
            .Select(line => line.ToCharArray())
            .ToArray();
    }

    protected override object SolvePart1(char[][] forest)
    {
        var numberOfSquares = 0;
        
        for (var row = 0; row < forest.Length; row++)
        {
            for (var column = 0; column < forest[0].Length; column++)
            {
                if (forest[row][column] != '#') continue;

                for (var squareSize = 1; row + squareSize < forest.Length && column + squareSize < forest[0].Length; squareSize++)
                {
                    if (forest[row + squareSize][column] == '#'
                        && forest[row][column + squareSize] == '#'
                        && forest[row + squareSize][column + squareSize] == '#')
                    {
                        numberOfSquares++;
                    }
                }
            }
        }
        
        return numberOfSquares;
    }

    protected override object SolvePart2(char[][] forest)
    {
        var numberOfSquares = 0;
        
        for (var row = 0; row < forest.Length; row++)
        {
            for (var column = 0; column < forest[0].Length; column++)
            {
                if (forest[row][column] != '#') continue;

                for (var squareSize = 1; row + squareSize < forest.Length && column + squareSize < forest[0].Length; squareSize++)
                {
                    for (var rotation = 0; row + squareSize + rotation < forest.Length && column - rotation >= 0; rotation++)
                    {
                        if (forest[row + rotation][column + squareSize] == '#'
                            && forest[row + squareSize][column - rotation] == '#'
                            && forest[row + squareSize + rotation][column + squareSize - rotation] == '#')
                        {
                            numberOfSquares++;
                        }
                    }
                }
            }
        }
        
        return numberOfSquares;    
    }
}
