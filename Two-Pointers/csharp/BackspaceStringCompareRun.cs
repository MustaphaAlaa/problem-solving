namespace csharp;

public static class BackspaceStringCompareRun
{
    public static void Run()
    {
        int success = 0,
            failed = 0;
        var cases = new Dictionary<(string S, string T), bool>
        {
            // LeetCode examples
            { ("ab#c", "ad#c"), true },
            { ("ab##", "c#d#"), true },
            { ("a#c", "b"), false },
            // No backspaces
            { ("abc", "abc"), true },
            { ("abc", "abd"), false },
            { ("", ""), true },
            // Backspaces at the beginning
            { ("#a", "a"), true },
            { ("##a", "a"), true },
            { ("###", ""), true },
            // Multiple backspaces
            { ("a##c", "#a#c"), true },
            { ("a###", ""), true },
            { ("abc###", ""), true },
            // Different final lengths
            { ("ab#c", "ac"), true },
            { ("abc#", "ab"), true },
            { ("abc#", "a"), false },
            // Different character positions
            { ("bxj##tw", "bxo#j##tw"), true },
            { ("nzp#o#g", "b#nzp#o#g"), true },
        };

        BackspaceStringCompare solution = new();

        ConsoleColor originalColor = Console.ForegroundColor;

        try
        {
            foreach (var (input, expected) in cases)
            {
                Console.ForegroundColor = originalColor;

                bool actual = solution.BackspaceCompare(input.S, input.T);

                string displayKey = $"s=\"{input.S}\", t=\"{input.T}\"";

                if (actual == expected)
                {
                    success++;
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine(
                        $"Case {displayKey}: Success (got {actual}, expected {expected})"
                    );
                }
                else
                {
                    failed++;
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
            Console.WriteLine($"Successful tests: {success}, failed tests: {failed}");
        }
    }
}
