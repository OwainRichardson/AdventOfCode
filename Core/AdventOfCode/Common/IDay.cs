namespace AdventOfCode.Common;

public interface IDay
{
    int Day { get; }
    int Year { get; }
    int Part { get; }
    string Execute();
}
