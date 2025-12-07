namespace AdventOfCode_2025_AOC;

public class Day02
{
    private static readonly string Filepath = Directory.GetCurrentDirectory() + @"\input_02.txt";
    
    public static void Solution_01()
    {
        var ranges = File.ReadAllLines(Filepath)[0].Split(',');
        List<long> invalidIds = new List<long>();
        
        foreach (string range in ranges)
        {
            var line = range.Split('-');
            string start = line[0];
            string end = line[1];


            // first is odd and second is even
            if (start.Length % 2 != 0 && end.Length % 2 == 0)
            {
                var start2 = "1" + string.Concat(Enumerable.Repeat("0", start.Length));
                long s = long.Parse(start2.Substring(0, start2.Length / 2));
                long temp = 0;
                do
                {
                    temp = (long)(s + s * Math.Pow(10, (double)start2.Length / 2));
                    if (temp >= long.Parse(start2) && temp <= long.Parse(end))
                    {
                        invalidIds.Add(temp);
                    }

                    s++;
                } while (temp < long.Parse(end));
            }
            
            // first and second are even
            if (start.Length % 2 == 0 && end.Length % 2 == 0)
            {
                long s = long.Parse(start.Substring(0, start.Length / 2));
                long temp = 0;
                do
                {
                    temp = (long)(s + s * Math.Pow(10, (double)start.Length / 2));
                    if (temp >= long.Parse(start) && temp <= long.Parse(end))
                    {
                        invalidIds.Add(temp);
                    }

                    s++;
                } while (temp < long.Parse(end));
            }
            
            // first is even and second is odd
            if (start.Length % 2 == 0 && end.Length % 2 != 0)
            {
                long s = long.Parse(start.Substring(0, start.Length / 2));
                long temp = 0;
                do
                {
                    temp = (long)(s + s * Math.Pow(10, s.ToString().Length));
                    if (temp >= long.Parse(start) && temp <= long.Parse(end))
                    {
                        invalidIds.Add(temp);
                    }
                    s++;
                } while (temp < (long)Math.Pow(10, end.Length - 1));
            }
        }

        Console.WriteLine(invalidIds.Sum(i => i));
    }
    
        public static void Solution_02()
    {
        var ranges = File.ReadAllLines(Filepath)[0].Split(',');
        List<long> invalidIds = new List<long>();

        foreach (string range in ranges)
        {
            var line = range.Split('-');
            string start = line[0];
            string end = line[1];

            HashSet<long> tempIds = new HashSet<long>();
            
            // first and second are odd or even
            if ((start.Length % 2 != 0 && end.Length % 2 != 0) || (start.Length % 2 == 0 && end.Length % 2 == 0))
            {
                int divider = 1;
                while (divider <= start.Length / 2)
                {
                    if (start.Length % divider != 0)
                    {
                        divider++;
                        continue;
                    }

                    long s = long.Parse(start.Substring(0, divider));
                    long result;
                    do
                    {
                        int exp = start.Length - divider;

                        long number = 0;
                        while (exp > 0)
                        {
                            number += s * (long)Math.Pow(10, exp);
                            exp -= divider;
                        }

                        result = s + number;
                        if (result >= long.Parse(start) && result <= long.Parse(end))
                        {
                            tempIds.Add(result);
                        }

                        s++;
                    } while (result < long.Parse(end));

                    divider++;
                }
            }

            // // first is odd and second is even
            if (start.Length % 2 != 0 && end.Length % 2 == 0) // verify this
            {
                int divider = 1;
                if (start.Length == 1)
                {
                    start += "0";
                }
                while (divider <= start.Length / 2)
                {
                    if (start.Length % divider != 0)
                    {
                        divider++;
                        continue;
                    }
                    long s = long.Parse(start.Substring(0, divider));
                    long result;
                    do
                    {
                        int exp = start.Length - divider;
                
                        long number = 0;
                        while (exp > 0)
                        {
                            number += s * (long)Math.Pow(10, exp);
                            
                            exp -= divider;
                        }
                        result = s + number;
                        if (result >= long.Parse(start) && result <= long.Parse(end))
                        {
                            invalidIds.Add(result);
                        }
                
                        if (result == int.Parse(string.Concat(Enumerable.Repeat("9", start.Length))))
                        {
                            start = "1" + string.Concat(Enumerable.Repeat("0", start.Length));
                        }
                        s++;
                    } while (result < long.Parse(end));
                
                    divider++;
                }
            }

            // first is even and second is odd
            if (start.Length % 2 == 0 && end.Length % 2 != 0)
            {
                int divider = 1;
                while (divider <= start.Length / 2)
                {
                    if (start.Length % divider != 0)
                    {
                        divider++;
                        continue;
                    }

                    long s = long.Parse(start.Substring(0, divider));
                    long result;
                    do
                    {
                        int exp = start.Length - divider;

                        long number = 0;
                        while (exp > 0)
                        {
                            number += s * (long)Math.Pow(10, exp);

                            exp -= divider;
                        }

                        result = s + number;
                        if (result >= long.Parse(start) && result <= long.Parse(end))
                        {
                            tempIds.Add(result);
                        }

                        if (result == int.Parse(string.Concat(Enumerable.Repeat("9", start.Length))))
                        {
                            
                            divider++;
                            if (divider > start.Length / 2)
                            {
                                start = "1" + string.Concat(Enumerable.Repeat("0", start.Length));
                                divider = 1;
                            }
                            s = long.Parse(start.Substring(0, divider));
                            
                            continue;
                        }

                        s++;
                    } while (result < long.Parse(end));

                    divider++;
                }
            }

            foreach (var item in tempIds)
            {
                invalidIds.Add(item);
            }
        }
        
        Console.WriteLine($"Sum: {invalidIds.Sum(i => i)}");
    }
}
