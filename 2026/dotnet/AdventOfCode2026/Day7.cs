using System.Net.Sockets;
using AdventOfCode2026.Parsers;
using AdventOfCode2026.Types;

namespace AdventOfCode2026;

[Day(2026, 7)]
public sealed class Day7 : Day<Dictionary<string, string>>.WithParser<InstructionParser>
{
    private const string SHOVEL = "SHOVEL";
    public override object ExecutePart1()
    {
        if (!Input.TryGetValue(SHOVEL, out var shovel))
        {
            throw new InvalidDataException();
        }

        if (string.IsNullOrWhiteSpace(shovel))
        {
            throw new InvalidDataException();
        }

        var location = ParseInstruction(shovel);

        return location.ToString();
    }

    public override object ExecutePart2()
    {
        return base.ExecutePart2();
    }

    internal Coordinate ParseInstruction(string instruction)
    {
        var inst = instruction.Split(' ');

        // between
        if (inst.Any(i => i == "between"))
        {
            if (!Input.TryGetValue(inst[1], out var from))
            {
                throw new ArgumentException($"Failed to get value for key {inst[1]} while processing instruction {instruction}");
            }

            if (!Input.TryGetValue(inst[3], out var to))
            {
                throw new ArgumentException($"Failed to get value for key {inst[3]} while processing instruction {instruction}");
            }

            var fromResult = ParseInstruction(from);
            var toResult = ParseInstruction(to);

            var x = (fromResult.X - toResult.X) / 2;
            var y = (fromResult.Y - toResult.Y) / 2;

            return toResult.AddCoordinate(Coordinate.CreateCoordinate(x, y));
        }

        // at
        if (inst.Any(i => i == "at"))
        {
            return Coordinate.CreateCoordinate(inst.Last());
        }

        // from
        if (inst.Any(i => i == "from"))
        {
            if(!Input.TryGetValue(inst.Last(), out var from))
            {
                throw new ArgumentException($"Failed to get value for key {inst.Last()} while processing instruction {instruction}");
            }
            var fromResult = ParseInstruction(from);
            var toResult= Coordinate.CreateCoordinate(inst.First());

            return fromResult.AddCoordinate(toResult);
        }

        throw new NotImplementedException();
    }
}

public record Instruction();
