namespace AoC2026_05_1;

public class Button(string value)
{
    public string Value { get; } = value;

    private readonly Func<int, int> press = Parse(value);

    public int Press(int input)
    {
        var result = press(input);
        return result >= 10000 ? input : result;
    }

    private static Func<int, int> Parse(string value)
    {
        value = value.Trim('[', ']');

        if (value == "bksp")
        {
            return input => input / 10;
        }

        if (value == "oct")
        {
            return input => int.Parse(Convert.ToString(input, 8));
        }

        if (value.Length == 1)
        {
            return input => input * 10 + int.Parse(value);
        }

        if (value.Length == 2)
        {
            var operand = int.Parse(value[1].ToString());
            if (value[0] == '*')
            {
                return input => input * operand;
            }

            return input => input / operand;
        }

        var firstOperand = value[0];
        var secondOperand = value[3];

        return input => int.Parse(input.ToString().Replace(firstOperand, secondOperand));
    }
}