using Common;

namespace AoC2026;

public class Day01 : BaseLibraryDay
{
    private readonly string[] _input;   
    protected override int Year => 2026;

    public Day01()
    {
        _input = File.ReadAllLines(InputFilePath);
    }

    public override ValueTask<string> Solve_1() => new(
        GetGroups()
        .OrderByDescending(x => x.Count)
        .Take(3)
        .Select(x => int.Parse(x.Id))
        .Aggregate((acc, x) => acc * x)
        .ToString());


    public override ValueTask<string> Solve_2() => new(
        GetGroups()
        .OrderBy(x => x.Count)
        .Take(3)
        .Select(x => int.Parse(x.Id))
        .Aggregate((acc, x) => acc * x)
        .ToString());

    public IEnumerable<(string Id, int Count)> GetGroups() => _input.GroupBy(x => x)
            .Select(x => (x.Key, x.Count()));
}
