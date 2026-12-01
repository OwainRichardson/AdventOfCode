using AdventOfCode.Common;

namespace AdventOfCode._2026;

public class D_01_2 : IDay
{
    public int Day => 1;
    public int Year => 2026;
    public int Part => 2;

    public string Execute()
    {
        int[] inputs = File.ReadAllLines(@"2026\Data\day01.txt").Select(int.Parse).ToArray();

        IGrouping<int, int>[] groupedAndOrderedInputs = inputs.GroupBy(i => i).OrderBy(g => g.Count()).Take(3).ToArray();

        long value = 1;
        foreach (var group in groupedAndOrderedInputs)
        {
            value *= group.Key;
        }

        return value.ToString();
    }
}
