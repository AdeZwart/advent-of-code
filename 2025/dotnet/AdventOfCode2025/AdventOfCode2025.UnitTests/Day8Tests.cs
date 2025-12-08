namespace AdventOfCode2025.UnitTests
{
    public class Day8Tests
    {
        private readonly Day8 _day;
        public Day8Tests()
        {
            var rawInput = "162,817,812\r\n57,618,57\r\n906,360,560\r\n592,479,940\r\n352,342,300\r\n466,668,158\r\n542,29,236\r\n431,825,988\r\n739,650,466\r\n52,470,668\r\n216,146,977\r\n819,987,18\r\n117,168,530\r\n805,96,715\r\n346,949,466\r\n970,615,88\r\n941,993,340\r\n862,61,35\r\n984,92,344\r\n425,690,689";

            _day = new Day8()
            {
                Input = new Coordinate3DParser().Parse(rawInput)
            };
        }

        [Fact]
        public void Should_Execute_Part_One()
        {

        }
    }
}
