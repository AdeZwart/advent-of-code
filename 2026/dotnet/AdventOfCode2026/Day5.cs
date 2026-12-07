using AdventOfCode2026.Parsers;

namespace AdventOfCode2026;

[Day(2026, 5)]
public sealed class Day5 : Day<IEnumerable<string>>.WithParser<ButtonParser>
{
    public override object ExecutePart1()
    {
        var combinations = GetAllButtonCombinations();
        var results = new HashSet<int>();

        foreach (var combination in combinations)
        {
            var result = CalculateCombination(combination);

            if (!int.TryParse(result, out var r))
            {
                Console.WriteLine($"An error occured for result with value {result}");
            }

            results.Add(r);
        }

        return results.Sum();
    }

    public override object ExecutePart2()
    {
        return base.ExecutePart2();
    }

    private IEnumerable<string[]> GetAllButtonCombinations()
    {
        return Input.SelectMany(a => Input.SelectMany(b => Input.Select(c => new[] { a, b, c })));
    }

    private static string CalculateCombination(string[] combination)
    {
        var value = "0";
        foreach (var instruction in combination)
        {
            try
            {

                value = instruction switch
                {
                    var s when s.StartsWith('*') => Multiply(instruction, value),
                    var s when s.StartsWith('/') => Devide(instruction, value),
                    var s when s.Contains("->") => Replace(instruction, value),
                    var s when s.Contains("oct") => ToOctal(value),
                    var s when s.Contains("bksp") => Backspace(value),
                    _ => Append(instruction, value)
                };
            }
            catch (Exception)
            {
                Console.WriteLine($"Failed to run instruction {instruction} for combination: {string.Join(" ", combination)}");
            }
        }

        return value;
    }

    /// <summary>
    /// [A]: When pressed, appends A to the displayed value. 
    /// (If the displayed value was 0, it is replaced with A instead.) 
    /// So, if the screen currently shows 0, 
    /// pushing [3] once would change the value to 3, 
    /// and pushing it a second time would change the value to 33.
    /// </summary>
    /// <param name="instruction"></param>
    /// <param name="value"></param>
    /// <returns></returns>
    internal static string Append(string instruction, string value)
    {
        if (int.TryParse(value, out var result) && result == 0)
        {
            return instruction;
        }

        return $"{value}{instruction}";
    }

    /// <summary>
    /// [*A]: When pressed, multiplies the displayed value by A. 
    /// If the screen currently shows 0, pushing [*11] once would leave the value as 0; 
    /// if the screen currently shows 123, pushing [*11] would change the value to 1353.
    /// </summary>
    /// <param name="instruction"></param>
    /// <param name="value"></param>
    /// <returns></returns>
    /// <exception cref="NotImplementedException"></exception>
    internal static string Multiply(string instruction, string value)
    {
        if (value == "0")
        {
            return value;
        }

        if (!int.TryParse(value, out var numericValue))
        {
            throw new ArgumentException("Failed to parse value", value);
        }

        if (!int.TryParse(instruction.TrimStart('*'), out var numericInstruction))
        {
            throw new ArgumentException("Failed to parse instruction", instruction);
        }

        var result = numericValue * numericInstruction;

        return $"{result}";
    }

    /// <summary>
    /// [/A]: When pressed, divides the displayed value by A, rounded down. 
    /// If the screen currently shows 118, pushing [/7] would change the value to 16; 
    /// pushing [/7] again would change the value to 2.
    /// </summary>
    /// <param name="instruction"></param>
    /// <param name="value"></param>
    /// <returns></returns>
    /// <exception cref="NotImplementedException"></exception>
    internal static string Devide(string instruction, string value)
    {
        if (!decimal.TryParse(value, out var numericValue))
        {
            throw new ArgumentException("Failed to parse value", value);
        }

        if (!decimal.TryParse(instruction.TrimStart('/'), out var numericInstruction))
        {
            throw new ArgumentException("Failed to parse instruction", instruction);
        }

        var result = Math.Floor(numericValue / numericInstruction);

        return $"{result}";
    }

    /// <summary>
    /// [A->B]: When pressed, replaces all instances of A in the displayed value with B. 
    /// If the screen currently shows 101, pushing [1->8] would change the value to 808. 
    /// If the screen currently shows 0, pushing [0->8] would change the value to 8.
    /// </summary>
    /// <param name="instruction"></param>
    /// <param name="oldValue"></param>
    /// <param name="newValue"></param>
    /// <returns></returns>
    internal static string Replace(string instruction, string value)
    {
        var replacements = instruction.Split("->");

        return value.Replace(replacements[0], replacements[1]);
    }

    /// <summary>
    /// [oct]: When pressed, replaces the displayed value with the digits of its octal representation. 
    /// If the screen currently shows 123, pushing [oct] would change the value to 173; 
    /// pushing [oct] a second time would change the value to 255.
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    /// <exception cref="ArgumentException"></exception>
    /// <exception cref="NotImplementedException"></exception>
    internal static string ToOctal(string value)
    {
        if (!int.TryParse(value, out var @decimal))
        {
            throw new ArgumentException("Unable to parse input", value);
        }

        if (@decimal == 0)
        {
            return value;
        }

        var octal = new List<string>();

        while (@decimal > 0)
        {
            var oct = @decimal % 8;
            octal.Add($"{oct}");

            @decimal = @decimal / 8;
        }

        octal.Reverse();

        return string.Join(null, octal);
    }

    /// <summary>
    /// [bksp]: When pressed, removes the rightmost digit of the displayed value. 
    /// (If the displayed value only had one digit, the value becomes 0 instead.) 
    /// If the screen currently shows 26, pushing [bksp] would change the value to 2; 
    /// pushing [bksp] a second time would change the value to 0, 
    /// and pushing [bksp] again would leave the value as 0.
    /// </summary>
    /// <param name="value"></param>
    /// <returns>string</returns>
    internal static string Backspace(string value)
    {
        if (value.Length < 2)
        {
            return "0";
        }

        return value[..^1];
    }
}
