class Solution_FreqQuery
{

    // Complete the freqQuery function below.
    // static List<int> freqQuery(List<List<int>> queries) {


    // }

    static void Main(string[] args)
    {
        TextWriter textWriter = new StreamWriter(Environment.GetEnvironmentVariable("OUTPUT_PATH"), true);

        int q = Convert.ToInt32(Console.ReadLine().Trim());

        List<List<int>> queries = new List<List<int>>();

        for (int i = 0; i < q; i++)
        {
            queries.Add(Console.ReadLine().TrimEnd().Split(' ').ToList().Select(queriesTemp => Convert.ToInt32(queriesTemp)).ToList());
        }

        // List<int> ans = freqQuery(queries);

        // textWriter.WriteLine(String.Join("\n", ans));

        // textWriter.Flush();
        // textWriter.Close();
    }
}