namespace AdventOfCode_2025_AOC;

public class Day04
{
    private static readonly string Filepath = Directory.GetCurrentDirectory() + @"\input_04.txt";

    private static readonly List<int[]> Directions = new List<int[]>()
    {
        new []{-1, -1},
        new []{-1, 0},
        new []{-1, 1},
        new []{0, -1},
        new []{0, 1},
        new []{1, -1},
        new []{1, 0},
        new []{1, 1},
    };
    
    
    public static void Solution_01()
    {
        List<List<char>> data = PrepareData();
        PrintData(data);
        int rolls = 0;

        for (int row = 0; row < data.Count; row++)
        {
            for (int col = 0; col < data.Count; col++)
            {
                if (data[row][col] == '@')
                {
                    int adjecents = 0;
                    foreach (var direction in Directions)
                    {
                        int dirRow = direction[0];
                        int dirCol = direction[1];
                        try
                        {
                            if (data[row + dirRow][col + dirCol] == '@')
                            {
                                adjecents++;
                            }
                        }
                        catch (IndexOutOfRangeException)
                        {
                            continue;
                        }
                            
                    }
                    if (adjecents < 4)
                    {
                        rolls++;
                    }
                }
            }
        }
        Console.WriteLine($"Result: {rolls}");
    }
    
    public static void Solution_02()
    {
        List<List<char>> data = PrepareData();
        PrintData(data);
        int removed = 0;
        List<int[]> rollsToRemove = new List<int[]>();

        do
        {
            rollsToRemove.Clear();
            for (int row = 0; row < data.Count; row++)
            {
                for (int col = 0; col < data.Count; col++)
                {
                    if (data[row][col] == '@')
                    {
                        int adjecents = 0;
                        foreach (var direction in Directions)
                        {
                            int dirRow = direction[0];
                            int dirCol = direction[1];
                            try
                            {
                                if (data[row + dirRow][col + dirCol] == '@')
                                {
                                    adjecents++;
                                }
                            }
                            catch (IndexOutOfRangeException)
                            {
                                continue;
                            }
                        }
                        if (adjecents < 4)
                        {
                            removed++;
                            rollsToRemove.Add(new[] { row, col });
                        }
                    }
                }

                foreach (var remove in rollsToRemove)
                {
                    data[remove[0]][remove[1]] = 'x';
                }
            }
        } while (rollsToRemove.Count > 0);
        
        Console.WriteLine(removed);
    }

    private static List<List<char>> PrepareData()
    {
        List<List<char>> result = new List<List<char>>();
        string[] lines = File.ReadAllLines(Filepath);
        
        result.Add(new List<char>(Enumerable.Repeat('.', lines.Length + 2)));
        foreach (var line in lines)
        {
            List<char> row = new List<char>();
            row.Add('.');
            foreach (var @char in line)
            {
                row.Add(@char);
            }
            row.Add('.');
            result.Add(row);
        }
        result.Add(new List<char>(Enumerable.Repeat('.', lines.Length + 2)));

        return result;
    }

    private static void PrintData(List<List<char>> data)
    {
        foreach (var row in data)
        {
            foreach (var col in row)
            {
                Console.Write(col);
            }

            Console.WriteLine();
        }
    }
}


