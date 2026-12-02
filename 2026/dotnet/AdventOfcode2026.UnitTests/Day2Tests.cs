using AdventOfCode2026;

namespace AdventOfcode2026.UnitTests;

public class Day2Tests
{
    private readonly Day2 _day2;
    public Day2Tests()
    {
        _day2 = new Day2();
    }

    [Theory]
    [InlineData("obbvb", 16)]
    [InlineData("roygbv", 11)]
    [InlineData("vbgyor", 30)]
    [InlineData("vvvvvv", 35)]
    public void Day2Part1(string input, int expectedDistance)
    {
        // Arrange
        _day2.Input = input;

        // Act
        var result = _day2.ExecutePart1();

        // Assert
        Assert.Equal(expectedDistance, result);
    }

    [Theory]
    [InlineData("rybryb", 32)]
    [InlineData("groovyyoyo", 55)]
    [InlineData("roygbvroygbvroygbv", 103)]
    public void Day2Part2(string input, int expectedDistance)
    {
        // Arrange
        _day2.Input = input;

        // Act
        var result = _day2.ExecutePart2();

        // Assert
        Assert.Equal(expectedDistance, result);
    }
}
