namespace AdventOfCode2025.UnitTests
{
    public class Day5Tests
    {
        private readonly Day5 _day;
        public Day5Tests()
        {
            _day = new Day5()
            {
                Input = [
                    "3-5",
                    "10-14",
                    "16-20",
                    "12-18",
                    "",
                    "1",
                    "5",
                    "8",
                    "11",
                    "17",
                    "32",
                ]
            };
        }

        [Fact]
        public void Should_Get_Merged_Ranges()
        {
            // Arrange
            var orderedRanges = new List<(long, long)>()
            {
                (3,5),
                (10,14),
                (12,18),
                (16,20)
            };

            var expectedRanges = new List<(long, long)>()
            {
                (3,5),
                (10,20)
            };

            // Act
            var result = Day5.GetMergedRanges(orderedRanges);

            // Assert
            Assert.Equal(expectedRanges, result);
        }

        [Fact]
        public void Should_Get_Total_Fresh_ID_Count()
        {
            // Arrange
            var ranges = _day.ExtractFreshIdRanges();

            // Act
            var result = Day5.GetTotalFreshIdCount(ranges);

            // Assert
            Assert.Equal(14, result);
        }

        [Fact]
        public void Should_Extract_Fresh_ID_Ranges()
        {
            // Arrange
            var expected = new List<(long, long)>()
            {
                (3,5),
                (10,14),
                (16,20),
                (12,18)
            };

            // Act
            var result = _day.ExtractFreshIdRanges();

            // Assert
            Assert.Equal(expected, result);
        }

        [Fact]
        public void Should_Extract_Ingredient_IDs()
        {
            // Arrange
            var expected = new List<long>()
            {
                1,5,8,11,17,32
            };

            // Act
            var result = _day.ExtractIngredientIds();

            // Assert
            Assert.Equal(expected, result);
        }

        [Fact]
        public void Should_Get_Fresh_Ingredient_Count()
        {
            // Arrange
            var ranges = _day.ExtractFreshIdRanges();
            var ingredients = _day.ExtractIngredientIds();
            
            // Act
            var result = Day5.FindFreshIngredientCount(ranges, ingredients);

            // Assert
            Assert.Equal(3, result);
        }

        [Fact]
        public void Should_Get_Fresh_Ingredient_ID_Count()
        {
            var ranges = _day.ExtractFreshIdRanges();

            var freshIdCount = Day5.GetTotalFreshIdCount(ranges);

            Assert.Equal(14, freshIdCount);
        }
    }
}
