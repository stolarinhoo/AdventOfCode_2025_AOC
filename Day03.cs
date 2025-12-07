namespace AdventOfCode_2025_AOC;

public class Day03
{
    private static readonly string Filepath = Directory.GetCurrentDirectory() + @"/input_03.txt";

    public static void Solution_01()
    {
        string[] banks = File.ReadAllLines(Filepath);
        int sum = 0;
        
        foreach (string bank in banks)
        {
            int l = 0;
            int r = bank.Length - 1;
            int max = -1;
        
            while (l < r)
            {
                int l_val = int.Parse(bank[l].ToString());
                int r_val = int.Parse(bank[r].ToString());

                if (r_val <= l_val)
                {
                    r--;
                }
                if (r_val > l_val)
                {
                    l++;
                }
                if (r_val > l_val && l >= r)
                {
                    l = r;
                    r = bank.Length - 1;
                }
                if (l_val * 10 + r_val > max)
                {
                    max = l_val * 10 + r_val;
                }
            }
            sum += max;

        }

        Console.WriteLine($"Sum: {sum}");
    }
    
    public static void Solution_02()
    {
        string[] banks = File.ReadAllLines(Filepath);
        long sum = 0;
        
        foreach (string bank in banks)
        {
            List<string> maxDigits = new List<string>();
            int leftDigits = 12;
            int maxIndex = bank.Length - leftDigits;
            int pivot = 0;
            
            long max = -1;
            while (leftDigits > 0)
            {
                int maxDigit = -1;
                int pivotMaxDigit = -1;
                while (pivot <= maxIndex)
                {
                    int digit = int.Parse(bank[pivot].ToString());

                    if (digit > maxDigit)
                    {
                        maxDigit = digit;
                        pivotMaxDigit = pivot;
                    }

                    pivot++;
                }
                
                leftDigits--;
                maxIndex = bank.Length - leftDigits;
                pivot = pivotMaxDigit + 1;
                maxDigits.Add(maxDigit.ToString());
            }

            sum += long.Parse(string.Concat(maxDigits));
            Console.WriteLine(string.Concat(maxDigits));
        }

        Console.WriteLine($"Sum: {sum}");
    }
}
