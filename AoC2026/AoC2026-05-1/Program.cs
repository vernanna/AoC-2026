using AoC2026_05_1;
using AoC2026_shared;

var maximumNumberOfButtonPushes = 3;

var buttons = Input.ReadAllLines()
    .First()
    .Split(" ")
    .Select(button => new Button(button))
    .ToList();

var output = Enumerable.Range(0, maximumNumberOfButtonPushes + 1)
    .SelectMany(i => buttons.Variations(i, true))
    .Select(buttonSequence => buttonSequence.Aggregate(0, (acc, button) => button.Press(acc)))
    .Distinct()
    .Sum();

Console.WriteLine(output);