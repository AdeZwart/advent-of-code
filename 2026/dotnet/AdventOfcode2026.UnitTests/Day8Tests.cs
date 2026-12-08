using AdventOfCode2026;

namespace AdventOfcode2026.UnitTests;

public class Day8Tests
{
    private readonly Day8 _day;
    public Day8Tests()
    {
        _day = new Day8();
        _day.Input = _day.ParseInput("Seed: abcde\r\nPassword start: 60\r\nPassword length: 8");
    }

    [Fact]
    public void Day8Part1()
    {
        // Arrange
        // Act
        var result = _day.ExecutePart1();

        // Assert
        Assert.Equal("dceacbed", result);
    }
}
