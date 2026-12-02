namespace AdventOfCode_2026.Day02;

public class Part1
{
    public static void Solve()
    {
        // Látható, hogy egy irányított ciklikus gráfunk van, aminek minden élsúlyozása 1.
        // Ezt kiválthatjuk azzal hogyha a d(a,b) függvényt nézzük a csúcsok indexelésével
        Dictionary<char, int> waypoints = new()
        {
            ['r'] = 0,
            ['o'] = 1,
            ['y'] = 2,
            ['g'] = 3,
            ['b'] = 4,
            ['v'] = 5
        };
        int currentPosition = 0;
        int totalValue = 0;
        
        string input = File.ReadAllText("input2.txt").Trim();

        foreach (char instruction in input)
        {
            int nextPosition = waypoints[instruction];
            //a d(a,b) kiszámítható a (b-a+5) mod 6 + 1  egyenlettel, hogy mindig a megfelelő távolságot
            //adja az indexelt csúcsoktól
            totalValue += (nextPosition - currentPosition + 5) % 6 + 1;
            currentPosition = nextPosition;
        }

        Console.WriteLine(totalValue);
        

    }
}