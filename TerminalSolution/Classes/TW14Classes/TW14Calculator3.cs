namespace TerminalSolution.Classes.TW14Classes
{
    public class TW14Calculator3
    {
        private int[,] array;

        public TW14Calculator3()
        {
            array = GenerateRandomMatrix(5, 6);
        }
        private int[,] GenerateRandomMatrix(int size, int size1)
        {
            Random random = new Random();
            int[,] matrix = new int[size, size1];
            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size1; j++)
                {
                    matrix[i, j] = random.Next(0, 101);
                }
            }
            return matrix;
        }

        private double[] Averages()
        {
            int rows = array.GetLength(0);
            int cols = array.GetLength(1);
            double[] averages = new double[cols];

            for (int j = 0; j < cols; j++)
            {
                int sum = 0;
                int count = 0;

                for (int i = 0; i < rows; i++)
                {
                    if (array[i, j] > 0)
                    {
                        sum += array[i, j];
                        count++;
                    }
                }

                if (count > 0)
                {
                    averages[j] = (double)sum / count;
                }
                else
                {
                    averages[j] = 0;
                }
            }

            return averages;
        }

        private string CalculatorA(int[,] array)
        {
            string result = "";

            double[] averages = Averages();
            for (int j = 0; j < averages.Length; j++)
            {
                result += $"Столбец {j + 1}: {averages[j]:F2}\n";
            }

            return result;
        }
        public (string Original, string Modified) CalculateA()
        {
            string original = "Исходная матрица:\n";
            original += MatrixToString(array);
            string modified = $"Средние арифметические положительных элементов каждого столбца:\n";
            modified += CalculatorA(array);
            return (original, modified);
        }
        private string MatrixToString(int[,] matrix)
        {
            string result = "";
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    result += $"{matrix[i, j],6}";
                }
                result += "\n";
            }
            return result;
        }
    }
}