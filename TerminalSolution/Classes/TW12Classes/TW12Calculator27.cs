using System.Text;

namespace TerminalSolution.Classes.TW12Classes
{
    public class TW12Calculator27
    {
        private int[,] array;
        private int rows;
        private int cols;

        public TW12Calculator27()
        {
            Random random = new Random();
            rows = random.Next(3, 6);
            cols = random.Next(3, 6);
            array = new int[rows, cols];
            InputArray();
        }

        private void InputArray()
        {
            Random random = new Random();
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    array[i, j] = random.Next(0, 100);
                }
            }
        }

        public (string Original, string Modified) CalculateA()
        {
            string original = "Исходная матрица:\n";
            original += MatrixToString(array);

            HashSet<int> firstRowSet = new HashSet<int>();
            for (int j = 0; j < cols; j++)
            {
                firstRowSet.Add(array[0, j]);
            }

            int similarRowsCount = 0;
            for (int i = 0; i < rows; i++)
            {
                HashSet<int> currentRowSet = new HashSet<int>();
                for (int j = 0; j < cols; j++)
                {
                    currentRowSet.Add(array[i, j]);
                }

                if (firstRowSet.SetEquals(currentRowSet))
                {
                    similarRowsCount++;
                }
            }

            string modified = $"Количество строк, похожих на первую строку: {similarRowsCount}";
            return (original, modified);
        }

        private string MatrixToString(int[,] matrix)
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    sb.Append($"{matrix[i, j],6}");
                }
                sb.AppendLine();
            }
            return sb.ToString();
        }
    }
}

/*using System;

namespace TerminalSolution.Classes
{
    public class Calculator27(int rows, int cols)
    {
        private int[,] array = new int[rows, cols];
        Random random = new();
        public int[,] InputArray()
        {
            for (int i = 0; i < array.GetLength(0); i++)
            {
                for (int j = 0; j < array.GetLength(1); j++)
                {
                    array[i, j] = random.Next(0, 100);
                }
            }
            return array;
        }
        public string Calculate(int[,] array)
        {
            HashSet<int> firstRowSet = new HashSet<int>();
            for(int i = 0; i < cols; i++)
            {
                firstRowSet.Add(array[0, i]);
            }

            int similarRowsCount = 0;
            foreach (var row in array)
            {
                HashSet<int> currentRowSet = new HashSet<int>(row);
                if (firstRowSet.SetEquals(currentRowSet))
                {
                    similarRowsCount++;
                }
            }
            return $"Кол-во похожих на первую строк: {similarRowsCount}";
        }
    }
}*/