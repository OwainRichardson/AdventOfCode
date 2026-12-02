using AdventOfCode.Common;

namespace AdventOfCode._2026;

public class D_02_2 : IDay
{
    public int Day => 2;
    public int Year => 2026;
    public int Part => 2;

    private string Pattern = "roygbv";

    public string Execute()
    {
        char[] program = File.ReadAllLines(@"2026\Data\day02.txt")[0].ToCharArray();

        int totalMovements = 0;
        char currentColour = Pattern[0];

        program = RearrangeProgram(program, 'r', new());

        foreach (char nextColour in program)
        {
            int distanceToNextColour = CalculateDistance(nextColour, currentColour);

            totalMovements += distanceToNextColour;
            currentColour = nextColour;
        }

        return totalMovements.ToString();
    }

    private char[] RearrangeProgram(char[] program, char currentColour, List<char> newProgram = null)
    {
        if (program.Any(p => p == currentColour))
        {
            int numberOfSameColour = program.Count(p => p == currentColour);
            for (int i = 0; i < numberOfSameColour; i++)
            {
                newProgram.Add(currentColour);
            }

            program = program.Where(p => p != currentColour).ToArray();
        }

        Dictionary<char, int> distances = new();

        foreach (char nextColour in program.Distinct())
        {
            distances.Add(nextColour, CalculateDistance(nextColour, currentColour));
        }

        if (distances.Any())
        {
            return RearrangeProgram(program, distances.MaxBy(d => d.Value).Key, newProgram);
        }

        return newProgram.ToArray();
    }

    private int CalculateDistance(char nextColour, char currentColour)
    {
        if (nextColour == currentColour)
        {
            return Pattern.Length;
        }

        int distance = Pattern.IndexOf(nextColour) - Pattern.IndexOf(currentColour);

        if (distance < 0)
        {
            return Pattern.Length + distance;
        }

        return distance;
    }
}
