namespace AdventOfCode_2025_AOC;

public class Day05
{
    private static readonly string Filepath = Directory.GetCurrentDirectory() + @"\input_05.txt";
    
    public static void Solution_01()
    {
        (List<long[]> ranges, List<long> ids) = PrepareData();
        
        int fresh = 0;
        foreach (var id in ids)
        {
            foreach (var range in ranges)
            {
                long startRange = range[0];
                long endRange = range[1];
                if (id >= startRange && id <= endRange)
                {
                    fresh++;
                    break;
                }
            }
        }

        Console.WriteLine(fresh);
    }
    
    public static void Solution_02()
    {
        (List<long[]> ranges, _) = PrepareData();
        List<long[]> resultRanges = new List<long[]>();
        
        ranges.Sort((a, b) => a[0].CompareTo(b[0]));
        long result = 0;
        
        foreach (var range in ranges)
        {
            long startRange = range[0];
            long endRange = range[1];
            
            if (resultRanges.Count == 0)
            {
                resultRanges.Add(new long[] { startRange, endRange });
            }
            else
            {
                long endResultRange = resultRanges.Last()[1];
                long startResultRange = resultRanges.Last()[0];
                if (endResultRange >= startRange)
                {
                    resultRanges[^1] = new long[] { startResultRange, Math.Max(endRange, endResultRange) };
                }
                else
                {
                    resultRanges.Add(new long[] { startRange, endRange });
                }
            }
        }

        foreach (var range in resultRanges)
        {
            result += (range[1] - range[0] + 1);
        }

        Console.WriteLine($"Result: {result}");
    }

    private static (List<long[]> ranges, List<long> ids) PrepareData()
    {
        (List<long[]> ranges, List<long> ids) = (new List<long[]>(), new List<long>());
        var lines = File.ReadAllLines(Filepath);
        foreach (var line in lines)
        {
            if (line.Contains('-'))
            {
                var range = line.Split('-');
                ranges.Add(new long[] {long.Parse(range[0]), long.Parse(range[1])});
            }
            else
            {
                if (!string.IsNullOrEmpty(line))
                {
                    ids.Add(long.Parse(line));
                }
            }
        }

        return (ranges, ids);
    }
}
