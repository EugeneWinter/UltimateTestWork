namespace TerminalSolution.Classes.TW15Classes
{
    public class TW15Calculator6
    {
        private char[,] array = {
            { '+', '-', '*', '+', '*', '-' },
            { '*', '+', '-', '*', '+', '*' }
        };

        public (string Original, string Modified) CalculateA()
        {
            string original = "Матрица:\n" + MatrixToString(array);
            string modified = $"'+': {Count('+')}, '-': {Count('-')}, '*': {Count('*')}";
            return (original, modified);
        }

        private int Count(char target)
        {
            int count = 0;
            for (int i = 0; i < array.GetLength(0); i++)
                for (int j = 0; j < array.GetLength(1); j++)
                    if (array[i, j] == target) count++;
            return count;
        }

        private string MatrixToString(char[,] matrix)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                    sb.Append($"{matrix[i, j],3}");
                sb.AppendLine();
            }
            return sb.ToString();
        }
    }
}