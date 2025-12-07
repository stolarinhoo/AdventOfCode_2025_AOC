namespace AdventOfCode_2025_AOC;

public class Day01
{
    private static readonly string Filepath = Directory.GetCurrentDirectory() + @"/input_01.txt";
    
    public static void Solution_01()
    {
        string[] rotations = File.ReadAllLines(Filepath);

        long counter = 0;
        long point = 50;
        foreach(string rotation in rotations) {

            if (rotation.Contains('L'))
            {
                point -= ParseRotation(rotation);
                if (point < 0)
                {
                    point += 100;
                }
                if (point == 0)
                {
                    counter++;
                }
                Console.WriteLine($"The dial is rotated {ParseRotation(rotation)} to point at {point}.");
            }
            else
            {
                point += ParseRotation(rotation);
                if (point >= 100)
                {
                    point -= 100;
                }
                if (point == 0)
                {
                    counter++;
                }
                Console.WriteLine($"The dial is rotated {ParseRotation(rotation)} to point at {point}.");
            }
            
        }
        
        Console.WriteLine($"Counter: {counter}");
    }

    public static void Solution_02()
    {
        string[] rotations = File.ReadAllLines(Filepath);

        long counter = 0;
        long point = 50;
        foreach(string rotation in rotations) {

            if (rotation.Contains('L'))
            {
                (long rot, int ticks) = ParseRotation2(rotation);
                counter += ticks;

                point -= rot;
                if (point < 0)
                {
                    point += 100;
                    if (point + rot != 100)
                    {
                        counter++;
                    }
                    
                }
                if (point == 0)
                {
                    counter++;
                }
                Console.WriteLine($"The dial is rotated {ParseRotation(rotation)} to point at {point}. Ticks: {counter}");
            }
            else
            {
                (long rot, int ticks) = ParseRotation2(rotation);
                counter += ticks;
                point += rot;
                if (point == 0)
                {
                    counter++;
                }
                else if (point >= 100)
                {
                    point -= 100;
                    if (point - rot != 0)
                    {
                        counter++;
                    }
                }
                
                Console.WriteLine($"The dial is rotated {ParseRotation(rotation)} to point at {point}. Ticks: {counter}");
            }
            
        }
        
        Console.WriteLine($"Counter: {counter}");
    }
    
    private static long ParseRotation(string input)
    {
        int ticks = 0;
        var rotation = input[1..];
        if (rotation.Length >= 3)
        {
            return long.Parse(rotation[^2..^0]);
        }
        return long.Parse(rotation);
    }

    
    private static (long, int) ParseRotation2(string input)
    {
        int ticks = 0;
        var rotation = input[1..];
        if (rotation.Length >= 3)
        {
            ticks = int.Parse(rotation.Substring(0, rotation.Length - 2));
            return (long.Parse(rotation[^2..^0]), ticks);
            
        }
        return (long.Parse(rotation), ticks);
    }
}
