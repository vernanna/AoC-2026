using System.Text;

namespace AoC2026_shared;

public static class Combinatorics
{
    public static long NumberOfPermutations(long n, bool withRepetition) => NumberOfPermutations(n, n, withRepetition);

    public static long NumberOfPermutations(long n, long r, bool withRepetition) =>
        withRepetition ? (long)Math.Pow(n, r) : Factorial(n) / Factorial(n - r);

    public static long NumberOfCombinations(long n, bool withRepetition) => NumberOfCombinations(n, n, withRepetition);

    public static long NumberOfCombinations(long n, long r, bool withRepetition) => withRepetition
        ? Factorial(r + n - 1) / (Factorial(r) * Factorial(n - 1))
        : Factorial(n) / (Factorial(r) * Factorial(n - r));

    private static long Factorial(long n) => n <= 1 ? 1 : n * Factorial(n - 1);

    public static IEnumerable<IEnumerable<T>> Permutations<T>(this IEnumerable<T> items, int r)
    {
        if (r == 0)
        {
            yield return Array.Empty<T>();
        }
        else
        {
            var startingElementIndex = 0;
            var startingElements = items.ToList();
            foreach (var startingElement in startingElements)
            {
                var remainingItems = startingElements.SkipIndex(startingElementIndex);

                foreach (var permutationOfRemainder in remainingItems.Permutations(r - 1))
                {
                    yield return new List<T> { startingElement }.Concat(permutationOfRemainder);
                }

                startingElementIndex += 1;
            }
        }
    }

    public static IReadOnlyCollection<IReadOnlyCollection<T>> Variations<T>(this IEnumerable<T> items, int r, bool withRepetition) => items.ToList().Variations(r, withRepetition);

    private static List<List<T>> Variations<T>(this List<T> items, int r, bool withRepetition)
    {
        if (items.Count < r)
        {
            throw new ArgumentException("r must be less than or equal to the number of items");
        }

        if (r == 0)
        {
            return [[]];
        }

        if (r == 1)
        {
            return items.Select(item => new List<T> { item }).ToList();
        }

        var result = new List<List<T>>();
        foreach (var item in items)
        {
            var remainingItems = withRepetition ? items : items.Except(item).ToList();
            if (remainingItems.Count < r - 1)
            {
                continue;
            }

            foreach (var variation in remainingItems.Variations(r - 1, withRepetition))
            {
                result.Add(variation.Prepend(item).ToList());
            }
            
        }
        
        return result;
    }

    public static IReadOnlyCollection<IReadOnlyCollection<T>> Combinations<T>(this IEnumerable<T> items, int r) =>
        items.ToList().Combinations(r);

    // private static List<List<T>> Combinations<T>(this List<T> items, int r)
    // {
    //     if (r > items.Count)
    //     {
    //         throw new ArgumentException("r must be less than or equal to the number of items");
    //     }
    //
    //     if (r == 0 || items.Count == 0)
    //     {
    //         return [];
    //     }
    //
    //     if (r == 1)
    //     {
    //         return items.Select(item => new List<T> { item }).ToList();
    //     }
    //
    //     return items
    //         .SelectMany((startingElement, index) =>
    //         {
    //             var remainingItems = items.Skip(index + 1).ToList();
    //             if (remainingItems.Count < r - 1)
    //             {
    //                 return [];
    //             }
    //
    //             return remainingItems.Combinations(r - 1).Do<List<List<T>>, List<T>>(combinationsOfRemainder =>
    //                 combinationsOfRemainder.Add(startingElement));
    //         })
    //         .ToList();
    // }
    
    private static List<HashSet<T>> Combinations<T>(this List<T> items, int r)
    {
        if (r > items.Count)
        {
            throw new ArgumentException("r must be less than or equal to the number of items");
        }

        if (r == 0 || items.Count == 0)
        {
            return [];
        }

        var combinations = items.Select(item => new HashSet<T> { item }).ToList();

        for (var i = 1; i < r; i++)
        {
            foreach (var item in items)
            {
                var newCombinations = new List<HashSet<T>>();
                foreach (var combination in combinations)
                {
                    if (combination.Contains(item))
                    {
                        continue;
                    }
                    
                    newCombinations.Add([..combination, item]);
                }
                combinations.AddRange(newCombinations);
            }
        }
        
        return combinations.Where(combination => combination.Count == r).ToList();
    }
}