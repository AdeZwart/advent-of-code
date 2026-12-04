using System;
using System.Collections.Generic;
using System.Text;
using AdventOfCode2026;

namespace AdventOfcode2026.UnitTests;

public class Day3Tests
{
    private readonly Day3 _day3;
    public Day3Tests()
    {
        _day3 = new Day3();
    }

    [Theory]
    [InlineData("#...#\n.....\n.....\n.....\n#...#", 1)]
    [InlineData(".#..#\n.....\n.....\n.#..#\n.....", 1)]
    [InlineData("#..#\n.##.\n.##.\n#..#", 2)]
    [InlineData("#...#..\r\n.......\r\n..#...#\r\n.......\r\n#...#..\r\n.......\r\n..#...#", 2)]
    [InlineData("#.#.#\n.....\n#.#.#\n.....\n#.#.#", 5)]
    [InlineData("#####\n#####\n#####\n#####\n#####", 30)]
    public void Day3Part1(string Input, int ExpectedResult)
    {
        // Arrange
        _day3.Input = _day3.ParseInput(Input);

        // Act
        var result = _day3.ExecutePart1();

        // Assert
        Assert.Equal(ExpectedResult, result);
    }
}
