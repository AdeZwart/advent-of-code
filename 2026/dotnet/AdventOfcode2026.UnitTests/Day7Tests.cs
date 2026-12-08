using AdventOfCode2026;

namespace AdventOfcode2026.UnitTests;

public class Day7Tests
{
    private readonly Day7 _day;

    public Day7Tests()
    {
        _day = new Day7();
        _day.Input = _day.ParseInput("A is at 10606,13707\r\nB is +17,-161 from A\r\nC is -91,+60 from D\r\nE is at 10379,13888\r\nG is +0,-0 from H\r\nSHOVEL is between F and C\r\nF is at 9960,13817\r\nD is between E and B");
    }

    [Fact]
    public void Day7Part1()
    {
        // Arrange

        // Act
        var result = _day.ExecutePart1();

        // Assert
        Assert.Equal("10185,13797", result);
    }
}
