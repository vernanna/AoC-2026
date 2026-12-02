using AoC2026_shared;

var sequence = "roygbv";
var input = Input.ReadAllLines().Single();
var instructions = sequence.ToDictionary(c => c, c => input.Count(i => i == c));

var output = 0;
var currentPositionInSequence = 0;
foreach (var waypoint in input)
{
    var nextBestPosition = currentPositionInSequence;
    while (instructions[sequence[nextBestPosition]] <= 0)
    {
        nextBestPosition = nextBestPosition == 0 ? sequence.Length - 1 : nextBestPosition - 1;
    }
    
    var newPositionInSequence = nextBestPosition;
    if (newPositionInSequence > currentPositionInSequence)
    {
        output += newPositionInSequence - currentPositionInSequence;
    }
    else
    {
        output += sequence.Length - currentPositionInSequence + newPositionInSequence;
    }
    
    instructions[sequence[newPositionInSequence]]--;
    currentPositionInSequence = newPositionInSequence;
}

Console.WriteLine(output);