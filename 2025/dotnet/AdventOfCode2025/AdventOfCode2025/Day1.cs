namespace AdventOfCode2025
{
    [Day(2025, 1)]
    public sealed class Day1 : Day.NewLineSplitParsed<string>
    {
        public const string LEFT = "L";
        public const string RIGHT = "R";

        public const int START_POINT = 50;

        public override object ExecutePart1()
        {
            int password = 0;
            int dialValue = START_POINT;

            foreach (var instruction in Input)
            {
                var direction = instruction[..1];
                var value = int.Parse(instruction[1..]);

                (dialValue, _) = RotateDial(direction, value, dialValue);

                Console.WriteLine($"Instruction: {instruction}, Result: {dialValue}, Password: {password}");

                if (dialValue == 0)
                {
                    password++;
                }
            }

            return password;
        }

        public override object ExecutePart2()
        {
            int password = 0;
            int zeroCounter = 0;
            int dialValue = START_POINT;

            foreach (var instruction in Input)
            {
                var direction = instruction[..1];
                var value = int.Parse(instruction[1..]);

                (dialValue, var clickCounter) = RotateDial(direction, value, dialValue);

                Console.WriteLine($"Instruction: {instruction}, Result: {dialValue}, Password: {password}, Click counts: {clickCounter}");

                if (dialValue == 0)
                {
                    password++;
                }

                zeroCounter += clickCounter;
            }

            return password + zeroCounter;
        }

        public static (int, int) RotateDial(string direction, int value, int dialValue)
        {
            var clickCounter = 0;
            var newDialValue = dialValue;

            if (direction == LEFT)
            {
                newDialValue -= value;
                while (newDialValue < 0)
                {
                    clickCounter++;
                    newDialValue = 100 + newDialValue;
                }

                if (dialValue == 0 && clickCounter > 0)
                {
                    clickCounter--;
                }
            }

            if (direction == RIGHT)
            {
                newDialValue += value;
                while (newDialValue >= 100)
                {
                    clickCounter++;
                    newDialValue = newDialValue - 100;
                }

                if (newDialValue == 0 && clickCounter > 0)
                {
                    clickCounter--;
                }
            }

            return (newDialValue, clickCounter);
        }
    }
}
