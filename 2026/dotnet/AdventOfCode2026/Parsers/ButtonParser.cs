namespace AdventOfCode2026.Parsers;

public sealed class ButtonParser : IParser<IEnumerable<string>>
{
    public IEnumerable<string> Parse(string rawInput)
    {
        var buttons = new List<string>();

        var rawButtons = rawInput.Split(' ');
        foreach(var button in rawButtons)
        {
            buttons.Add(button.Trim('[').Trim(']'));
        }

        return buttons;
    }
}
