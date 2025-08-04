namespace TerminalSolution.Classes.TW15Classes
{
    public class TW15Calculator21
    {
        private char[,] array;

        public TW15Calculator21()
        {
            array = GenerateRandomMatrix(5, 4);
        }

        public (string Original, string Modified) CalculateA()
        {
            string original = "Матрица:\n" + MatrixToString(array);
            var counts = CountSymbols();
            string modified = $"*: {counts.star}, +: {counts.plus}";
            return (original, modified);
        }

        private (int star, int plus) CountSymbols()
        {
            int star = 0, plus = 0;
            for (int i = 0; i < array.GetLength(0); i++)
                for (int j = 0; j < array.GetLength(1); j++)
                {
                    if (array[i, j] == '*') star++;
                    else if (array[i, j] == '+') plus++;
                }
            return (star, plus);
        }

        private char[,] GenerateRandomMatrix(int rows, int cols)
        {
            Random random = new Random();
            char[,] matrix = new char[rows, cols];
            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    matrix[i, j] = (char)random.Next(33, 127);
            return matrix;
        }

        private string MatrixToString(char[,] matrix)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                    sb.Append($"{matrix[i, j],6}");
                sb.AppendLine();
            }
            return sb.ToString();
        }
    }
}