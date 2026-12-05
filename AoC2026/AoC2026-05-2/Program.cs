using AoC2026_05_1;
using AoC2026_shared;

var buttons = Input.ReadAllLines()
    .First()
    .Split(" ")
    .Select(button => new Button(button))
    .ToList();

var visitedNumbers = new HashSet<int>();
Visit(0);




var output = visitedNumbers.Sum();

Console.WriteLine(output);

void Visit(int input)
{
    if (!visitedNumbers.Add(input))
    {
        return;
    }

    buttons
        .Select(button => button.Press(input))
        .Distinct()
        .ToList()
        .ForEach(Visit);
}