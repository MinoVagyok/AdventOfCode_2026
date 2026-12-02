namespace AdventOfCode_2026.Day02;

public class Part2
{
    public static void Solve()
    {
        Dictionary<char, int> waypoints = new()
        {
            ['r'] = 0,
            ['o'] = 1,
            ['y'] = 2,
            ['g'] = 3,
            ['b'] = 4,
            ['v'] = 5
        };

        int[] frequencies = new int[6];
        int currentPosition = 0;
        long totalValue = 0;

        string input = File.ReadAllText("input2.txt").Trim();
        foreach (char instruction in input)
        {
            frequencies[waypoints[instruction]]++;
        }
        
        for (int i = 0; i < 6; i++)
        {
            int nextPosition = (6 - i) % 6;
            
            if (frequencies[nextPosition] == 0)
            {
                continue;    
            }
            
            totalValue += (nextPosition - currentPosition + 5) % 6 + 1;
            totalValue += (frequencies[nextPosition] - 1) * 6L;

            frequencies[nextPosition] = 0;
            currentPosition = nextPosition;
        }

        Console.WriteLine(totalValue);
    }
}