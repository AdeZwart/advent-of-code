using AdventOfCode2026.Parsers;
using AdventOfCode2026.Types;

namespace AdventOfCode2026;

[Day(2026, 3)]
public sealed class Day3 : Day<List<List<char>>>.WithParser<GridParser>
{
    public override object ExecutePart1()
    {
        var trees = GetTreesFromInput();
        
        Console.WriteLine($"Total tree count: {trees.Count}");

        var squareCount = 0;

        foreach(var index in Enumerable.Range(0, trees.Count))
        {
            var x = trees[index].Coordinate.X;
            var y = trees[index].Coordinate.Y;

            Console.WriteLine($"Checking tree {index}/{trees.Count}");

            var increment = 1;

            // Check for tree square
            while (true)
            {
                try
                {
                    // Top Right
                    if (Input[y][x + increment] != '#') 
                    {
                        increment++;
                        continue; 
                    }

                    // Bottom Left
                    if (Input[y + increment][x] != '#') 
                    { 
                        increment++;
                        continue; 
                    }

                    // Bottom Right
                    if (Input[y + increment][x + increment] != '#') 
                    {
                        increment++;
                        continue; 
                    }

                    squareCount++;
                    increment++;
                }
                catch (ArgumentOutOfRangeException)
                {
                    break;
                }
            }
        }

        return squareCount;
    }

    public override object ExecutePart2()
    {
        return base.ExecutePart2();
    }

    private List<Tree> GetTreesFromInput()
    {
        var trees = new List<Tree>();

        foreach (var y in Enumerable.Range(0, Input.Count))
        {
            foreach (var x in Enumerable.Range(0, Input[y].Count))
            {
                if (Input[y][x] == '#')
                {
                    trees.Add(new Tree(Coordinate.CreateCoordinate(x, y)));
                }
            }
        }

        return trees;
    }
}

public record Tree(Coordinate Coordinate);
