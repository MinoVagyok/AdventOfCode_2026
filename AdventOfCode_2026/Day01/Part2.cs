namespace AdventOfCode_2026.Day01;

public static class Part2
{
    public static void Solve()
    {
        Span<int> frequencies =stackalloc int[1000];
        frequencies.Clear();

        foreach (var line in File.ReadLines("input.txt"))
        {
            //int.Parse(line) kiváltása
            int id = (line[0]-'0')*100
                +(line[1]-'0')*10+
                line[2]-'0';
            frequencies[id]++;
        }

        int first = 0;
        int second = 0;
        int third = 0;
        frequencies[0] = int.MaxValue;

        for (int id = 100; id < 1000; id++)
        {
            int count = frequencies[id];
            if (count == 0)
            {
                continue;
            }
            if (count < frequencies[first])
            {
                third = second;
                second = first;
                first = id;
            }
            else if (count < frequencies[second])
            {
                third = second;
                second = id;
            }
            else if (count < frequencies [third])
            {
                third = id;
            }
        }

        Console.WriteLine( first * second * third);
        
    }

}


