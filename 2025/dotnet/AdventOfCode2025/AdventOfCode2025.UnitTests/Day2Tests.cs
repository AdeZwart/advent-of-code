namespace AdventOfCode2025.UnitTests
{
    public class Day2Tests
    {
        private readonly Day2 _day2;
        public Day2Tests()
        {
            _day2 = new Day2()
            {
                Input = [
                    "11-22",
                    "95-115",
                    "998-1012",
                    "1188511880-1188511890",
                    "222220-222224",
                    "1698522-1698528",
                    "446443-446449",
                    "38593856-38593862",
                    "565653-565659",
                    "824824821-824824827",
                    "2121212118-2121212124"
                ]
            };
        }

        [Fact]
        public void Should_Execute_Part_One()
        {
            var result = (long)_day2.ExecutePart1();

            Assert.Equal(1227775554, result);
        }

        [Fact]
        public void Should_Execute_Part_Two()
        {
            var result = (long)_day2.ExecutePart2();

            Assert.Equal(4174379265, result);
        }

        [Fact]
        public void Should_Get_Invalid_Id_From_Small_Range()
        {
            _day2.Input = ["2-18"];

            var result = (long)_day2.ExecutePart1();

            Assert.Equal(11, result);
        }
    }
}
