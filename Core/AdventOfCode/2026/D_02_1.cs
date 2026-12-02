using AdventOfCode.Common;

namespace AdventOfCode._2026;

public class D_02_1 : IDay
{
    public int Day => 2;
    public int Year => 2026;
    public int Part => 1;

    private string Pattern = "roygbv";

    public string Execute()
    {
        char[] program = File.ReadAllLines(@"2026\Data\day02.txt")[0].ToCharArray();

        int totalMovements = 0;
        char currentColour = Pattern[0];

        foreach (char nextColour in program)
        {
            int distanceToNextColour = CalculateDistance(nextColour, currentColour);

            totalMovements += distanceToNextColour;
            currentColour = nextColour;
        }

        return totalMovements.ToString();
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
