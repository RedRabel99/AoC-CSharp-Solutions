using Common;
using Spectre.Console.Rendering;

namespace AoC2026;

public class Day02 : BaseLibraryDay
{
    protected override int Year => 2026;

    private readonly string _input;
    public Day02()
    {
        _input = File.ReadAllText(InputFilePath);
    }

    private readonly Dictionary<char, int> map = new() 
    {
        {'r', 0 },
        {'o', 1 },
        {'y', 2 },
        {'g', 3 },
        {'b', 4 },
        {'v', 5 }

    };

    public override ValueTask<string> Solve_1()
    {
        long sum = 0;
        char current = 'r';
        foreach(var c in _input)
        {
            sum += GetDistance(current, c);
            current = c;
        }

        return new(sum.ToString());
    }

    public override ValueTask<string> Solve_2()
    {
        var counts = _input.CountBy(x => x).ToDictionary();
        long sum = 0;
        int diffFromPrevious = 0;
        foreach (var c in "rvbgyo")
        {
            sum += OptimalDistance(c, diffFromPrevious, counts);
            diffFromPrevious = counts.TryGetValue(c, out _) ? 1 : diffFromPrevious + 1;
        }
        
        return new(sum.ToString());
    }

    private long OptimalDistance(char position, int diff, Dictionary<char, int> counts) => counts.TryGetValue(position, out var count) ? 6 - diff + (count - 1) * 6 : 0;

    private int GetDistance(char current, char next)
    {
        var a = map[current];
        var b = map[next];
        var n = map.Count;
        return (b - a - 1 + n) % n + 1;
    }
}
