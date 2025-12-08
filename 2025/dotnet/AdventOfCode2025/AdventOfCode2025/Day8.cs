namespace AdventOfCode2025
{
    public class Day8 : Day<IEnumerable<Coordinate3D>>.WithParser<Coordinate3DParser>
    {
        public override object ExecutePart1()
        {
            return base.ExecutePart1();
        }
    }

    public record Coordinate3D(long X, long Y, long Z);

    public class Coordinate3DParser() : IParser<IEnumerable<Coordinate3D>>
    {
        public IEnumerable<Coordinate3D> Parse(string rawInput)
        {
            var result = new List<Coordinate3D>();

            foreach (var inputLine in rawInput.Split(Environment.NewLine))
            {
                var coordinate = inputLine.Split(',').Select(long.Parse).ToList();

                result.Add(
                    new Coordinate3D(
                        X: coordinate[0], 
                        Y: coordinate[1], 
                        Z: coordinate[2]
                    )
                );
            }

            return result;
        }
    }
}
