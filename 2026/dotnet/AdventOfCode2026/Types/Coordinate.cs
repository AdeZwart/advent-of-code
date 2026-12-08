namespace AdventOfCode2026.Types;

public class Coordinate
{
    public int X { get; init; }
    public int Y { get; init; }

    private Coordinate(int x, int y)
    {
        this.X = x;
        this.Y = y;
    }

    public static Coordinate CreateCoordinate(int x, int y)
    {
        return new Coordinate(x, y);
    }

    public static Coordinate CreateCoordinate(string x, string y)
    {
        if (!int.TryParse(x, out int xResult) || !int.TryParse(y, out int yResult))
        {
            throw new ArgumentException("Invalid int value");
        }

        return new Coordinate(xResult, yResult);
    }

    /// <summary>
    /// Creates a valid coordinate from a raw string value formatted as "x,y"
    /// Example: "10410,13777"
    /// </summary>
    /// <param name="rawCoordinate"></param>
    /// <returns></returns>
    /// <exception cref="ArgumentException"></exception>
    public static Coordinate CreateCoordinate(string rawCoordinate)
    {
        if (!rawCoordinate.Contains(','))
        {
            throw new ArgumentException("Invalid raw coordinate");
        }

        var c = rawCoordinate.Split(',');
        return CreateCoordinate(c[0], c[1]);
    }

    public override string ToString() => $"{X},{Y}";
}

public static class CoordinateExtensions
{
    public static Coordinate AddCoordinate(this Coordinate from, Coordinate to)
    {
        var x = from.X + to.X;
        var y = from.Y + to.Y;

        return Coordinate.CreateCoordinate(x, y);
    }
}
