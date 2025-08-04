using System.Text;

namespace TerminalSolution.Classes.TW12Classes
{
    public class TW12Calculator26
    {
        private int[,] array;
        private int rows;
        private int cols;

        public TW12Calculator26()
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

            List<int> columns = Enumerable.Range(0, cols).ToList();
            columns.Sort((col1, col2) =>
            {
                for (int i = 0; i < rows; i++)
                {
                    int comparison = array[i, col2].CompareTo(array[i, col1]);
                    if (comparison != 0) return comparison;
                }
                return 0;
            });

            int[,] sortedArray = new int[rows, cols];
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    sortedArray[i, j] = array[i, columns[j]];
                }
            }

            string modified = "Матрица после сортировки столбцов:\n";
            modified += MatrixToString(sortedArray);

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

/*using System.Text;

namespace TerminalSolution.Classes
{
    public class Calculator26(int rows, int cols)
    {
        private int[,] array = new int[rows, cols];

        public string Calculate()
        {
            
            List<int> columns = Enumerable.Range(0, cols).ToList();

            columns.Sort((col1, col2) =>
            {
                for (int i = 0; i < cols; i++)
                {
                    int comparison = array[i, col2].CompareTo(array[i, col1]);
                    if (comparison != 0) return comparison;
                }
                return 0;
            });

            StringBuilder sb = new();

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    sb.Append(array[i, j]);
                    if (j < 4)
                    {
                        sb = sb.Append(",");
                    }
                }
            }
            return sb.ToString();
        }
    }
}*/