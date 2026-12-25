public static class StringToIntegerRun
{
    public static void Run()
    {
        long lng = 8_000_000_000;
        var cases = new Dictionary<string, int>
        {
            { "0-1", 0 },
            { "+-12", 0 },
            { "  123", 123 },
            { "Wrong 123", 0 },
            { "  -123", -123 },
            { "  +123", 123 },
            { "aa+123", 0 },
            { "000123", 123 },
            { "123", 123 },
            { "12+3", 12 },
            { "12 3", 12 },
            { Convert.ToString(lng), int.MaxValue },
            { Convert.ToString(lng * -1), int.MinValue },
        };
        StringToInteger8 stoi = new();

        ConsoleColor originalColor = Console.ForegroundColor;

        try
        {
            foreach (var (input, expected) in cases)
            {
                int actual = stoi.MyAtoi(input);
                string displayKey = input.Replace(' ', '_');

                if (actual == expected)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"Case {displayKey}: Success");
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine(
                        $"Case {displayKey}: Failed (got {actual}, expected {expected})"
                    );
                }
            }
        }
        finally
        {
            Console.ForegroundColor = originalColor;
        }
    }
}
