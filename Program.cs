
/*(#867).Given a 2D integer array matrix, return the transpose of matrix.

The transpose of a matrix is the matrix flipped over its main diagonal, switching the matrix's row and column indices.

Example 1:

Input: matrix = [[1,2,3],[4,5,6],[7,8,9]]

Output: [[1,4,7],[2,5,8],[3,6,9]]

Example 2:

Input: matrix = [[1,2,3],[4,5,6]]

Output: [[1,4],[2,5],[3,6]]*/


public class MatrixTranspose
{
    public int[][] Transpose(int[][] matrix)
    {
        int rows = matrix.Length;
        int cols = matrix[0].Length;

        int[][] transposed = new int[cols][];
        for (int i = 0; i < cols; i++)
        {
            transposed[i] = new int[rows];
            for (int j = 0; j < rows; j++)
            {
                transposed[i][j] = matrix[j][i];
            }
        }
        return transposed;
    }

    // Helper method to print any 2D integer array
    public void PrintMatrix(int[][] matrix)
    {
        for (int i = 0; i < matrix.Length; i++)
        {
            for (int j = 0; j < matrix[i].Length; j++)
            {
                Console.Write(matrix[i][j] + " ");
            }
            Console.WriteLine();
        }
    }

    public static void Main()
    {
        // Create an example matrix
        int[][] matrix = new int[][]
        {
            new int[] { 1, 2, 3 },
            new int[] { 4, 5, 6 }
        };

        MatrixTranspose mt = new MatrixTranspose();

        Console.WriteLine("Original Matrix:");
        mt.PrintMatrix(matrix);

        int[][] transposed = mt.Transpose(matrix);

        Console.WriteLine("\nTransposed Matrix:");
        mt.PrintMatrix(transposed);

        Console.WriteLine("\nPress Enter to Exit: ");
        Console.ReadLine();
    }
}