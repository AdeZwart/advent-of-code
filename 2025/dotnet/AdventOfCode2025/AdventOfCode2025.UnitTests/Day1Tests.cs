namespace AdventOfCode2025.UnitTests
{
    public class Day1Tests
    {
        [Theory]
        [InlineData(Day1.LEFT, 68, 50, 82)]
        [InlineData(Day1.LEFT, 30, 82, 52)]
        [InlineData(Day1.RIGHT, 48, 52, 0)]
        [InlineData(Day1.LEFT, 5, 0, 95)]
        [InlineData(Day1.RIGHT, 60, 95, 55)]
        [InlineData(Day1.LEFT, 55, 55, 0)]
        [InlineData(Day1.LEFT, 1, 0, 99)]
        [InlineData(Day1.LEFT, 99, 99, 0)]
        [InlineData(Day1.RIGHT, 14, 0, 14)]
        [InlineData(Day1.LEFT, 82, 14, 32)]
        [InlineData(Day1.RIGHT, 525, 0, 25)]
        [InlineData(Day1.LEFT, 325, 25, 0)]
        public void RotateDial_should_rotate_to_correct_value(string direction, int value, int dialValue, int expectedResult)
        {
            var (result, _) = Day1.RotateDial(direction, value, dialValue);

            Assert.Equal(expectedResult, result);
        }

        [Theory]
        [InlineData(Day1.LEFT, 68, 50, 82, 1)]
        [InlineData(Day1.LEFT, 30, 82, 52, 0)]
        [InlineData(Day1.RIGHT, 48, 52, 0, 0)]
        [InlineData(Day1.LEFT, 5, 0, 95, 0)]
        [InlineData(Day1.RIGHT, 60, 95, 55, 1)]
        [InlineData(Day1.LEFT, 55, 55, 0, 0)]
        [InlineData(Day1.LEFT, 1, 0, 99, 0)]
        [InlineData(Day1.LEFT, 99, 99, 0, 0)]
        [InlineData(Day1.RIGHT, 14, 0, 14, 0)]
        [InlineData(Day1.LEFT, 82, 14, 32, 1)]
        [InlineData(Day1.RIGHT, 525, 0, 25, 5)]
        [InlineData(Day1.LEFT, 325, 25, 0, 3)]
        public void RotateDial_should_include_zero_counters(string direction, int value, int dialValue, int expectedResult, int expectedClicks)
        {
            var (result, clickCounter) = Day1.RotateDial(direction, value, dialValue);

            Assert.Equal(expectedResult, result);
            Assert.Equal(expectedClicks, clickCounter);
        }
    }
}
