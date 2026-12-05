// LeetCode
// 73. Set Matrix Zero
public class SetMatrixZeroes
{
    public void SetZeroes(int[][] matrix)
    {
        var zeroColumnIndicesByRow = GetZeroColumnIndicesByRow(matrix);

        foreach (var (rowIndex, columnIndices) in zeroColumnIndicesByRow)
        {
            foreach (var columnIdx in columnIndices)
            {
                SetRowAndColumnToZero(matrix, rowIndex, columnIdx);
            }
        }

        PrintJaggedArray(matrix);
    }

    private void SetRowAndColumnToZero(int[][] matrix, int rowIdx, int columnIdx)
    {
        for (int i = 0; i < matrix.Length; i++)
        {
            if (i == rowIdx)
            {
                for (int col = 0; col < matrix[i].Length; col++)
                    matrix[i][col] = 0;
                continue;
            }

            matrix[i][columnIdx] = 0;
        }
    }

    private Dictionary<int, List<int>> GetZeroColumnIndicesByRow(int[][] matrix)
    {
        Dictionary<int, List<int>> zeroColumnsByRow = new();

        for (int row = 0; row < matrix.Length; row++)
        {
            for (int col = 0; col < matrix[row].Length; col++)
            {
                if (matrix[row][col] == 0)
                {
                    if (!zeroColumnsByRow.TryGetValue(row, out List<int>? cols))
                    {
                        cols = [];
                        zeroColumnsByRow[row] = cols;
                    }
                    cols.Add(col);
                }
            }
        }
        return zeroColumnsByRow;
    }

    private static void PrintJaggedArray(int[][] matrix)
    {
        foreach (var row in matrix)
        {
            System.Console.WriteLine(string.Join(", ", row));
        }
    }
}
