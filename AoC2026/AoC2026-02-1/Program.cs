using AoC2026_shared;

var sequence = "roygbv";
var input = Input.ReadAllLines().Single();

var output = 0;
var currentPositionInSequence = 0;
foreach (var waypoint in input)
{
    var newPositionInSequence = sequence.IndexOf(waypoint);
    if (newPositionInSequence > currentPositionInSequence)
    {
        output += newPositionInSequence - currentPositionInSequence;
    }
    else
    {
        output += sequence.Length - currentPositionInSequence + newPositionInSequence;
    }
    
    currentPositionInSequence = newPositionInSequence;
}

Console.WriteLine(output);