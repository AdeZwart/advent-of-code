using System;
using System.Collections.Generic;
using System.Text;
using AdventOfCode2026;

namespace AdventOfcode2026.UnitTests;

public class Day5Tests
{
    private readonly Day5 _day5;

    public Day5Tests()
    {
        _day5 = new Day5();
    }

    [Theory]
    [InlineData("[3]", "3")]
    [InlineData("[3] [3]", "33")]
    [InlineData("[3] [3] [3]", "333")]
    public void Should_Append(string input, string expectedValue)
    {
        // Arrange
        var instructions = _day5.ParseInput(input);

        // Act
        var result = "0";
        foreach(var instruction in instructions)
        {
            result = Day5.Append(instruction, result);
        }

        // Assert
        Assert.Equal(expectedValue, result);
    }

    [Theory]
    [InlineData("0", "[*11]", "0")]
    [InlineData("123", "[*11]", "1353")]
    public void Should_Multiply(string currentValue, string input, string expectedValue)
    {
        // Arrange
        var instructions = _day5.ParseInput(input);

        // Act
        var result = currentValue;
        foreach(var instruction in instructions)
        {
            result = Day5.Multiply(instruction, result);
        }

        // Assert
        Assert.Equal(expectedValue, result);
    }

    [Theory]
    [InlineData("118", "[/7]", "16")]
    [InlineData("16", "[/7]", "2")]
    public void Should_Devide(string currentValue, string input, string expectedValue)
    {
        // Arrange
        var instructions = _day5.ParseInput(input);

        // Act
        var result = currentValue;
        foreach(var instruction in instructions)
        {
            result = Day5.Devide(instruction, result);
        }

        // Assert
        Assert.Equal(expectedValue, result);
    }

    [Theory]
    [InlineData("101", "[1->8]", "808")]
    [InlineData("0", "[0->8]", "8")]
    public void Should_Replace(string currentValue, string input, string expectedValue)
    {
        // Arrange
        var instructions = _day5.ParseInput(input);

        // Act
        var result = currentValue;
        foreach(var instruction in instructions)
        {
            result = Day5.Replace(instruction, result);
        }

        // Assert
        Assert.Equal(expectedValue, result);
    }

    [Theory]
    [InlineData("123", "[oct]", "173")]
    [InlineData("173", "[oct]", "255")]
    [InlineData("0", "[oct]", "0")]
    public void Should_ConvertToOct(string currentValue, string input, string expectedValue)
    {
        // Arrange
        var instructions = _day5.ParseInput(input);

        // Act
        var result = currentValue;
        foreach (var instruction in instructions)
        {
            result = Day5.ToOctal(result);
        }

        // Assert
        Assert.Equal(expectedValue, result);
    }

    [Theory]
    [InlineData("26", "[bksp]", "2")]
    [InlineData("2", "[bksp]", "0")]
    [InlineData("0", "[bksp]", "0")]
    public void Should_Backspace(string currentValue, string input, string expectedValue)
    {
        // Arrange
        var instructions = _day5.ParseInput(input);

        // Act
        var result = currentValue;
        foreach (var instruction in instructions)
        {
            result = Day5.Backspace(result);
        }

        // Assert
        Assert.Equal(expectedValue, result);
    }

    [Fact]
    public void Day5Part1()
    {
        // Arrange
        _day5.Input = _day5.ParseInput("[9] [*9] [/2] [1->9] [oct] [bksp]");

        // Act
        var result = _day5.ExecutePart1();

        // Assert
        Assert.Equal(4268, result);
    }
}
