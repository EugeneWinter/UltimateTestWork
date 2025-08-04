namespace TerminalSolution.Classes.TW14Classes
{
    public class TW14Calculator9
    {
        private int[,] array;

        public TW14Calculator9()
        {
            array = GenerateRandomMatrix(5, 6);
        }

        private int[,] GenerateRandomMatrix(int rows, int cols)
        {
            Random random = new Random();
            int[,] matrix = new int[rows, cols];
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    matrix[i, j] = random.Next(0, 101);
                }
            }
            return matrix;
        }

        private double[] Averages(int[,] array)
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

        private int[] Max(int[,] array)
        {
            int rows = array.GetLength(0);
            int[] maxValues = new int[rows];

            for (int i = 0; i < rows; i++)
            {
                int max = array[i, 0];
                for (int j = 1; j < array.GetLength(1); j++)
                {
                    if (array[i, j] > max)
                    {
                        max = array[i, j];
                    }
                }
                maxValues[i] = max;
            }

            return maxValues;
        }

        private int[] Min(int[,] array)
        {
            int rows = array.GetLength(0);
            int[] minValues = new int[rows];

            for (int i = 0; i < rows; i++)
            {
                int min = array[i, 0];
                for (int j = 1; j < array.GetLength(1); j++)
                {
                    if (array[i, j] < min)
                    {
                        min = array[i, j];
                    }
                }
                minValues[i] = min;
            }

            return minValues;
        }

        public string CalculatorA(int[,] array)
        {
            double[] averages = Averages(array);
            string result = "\nСредние арифметические положительных элементов каждого столбца:\n";
            for (int j = 0; j < averages.Length; j++)
            {
                result += $"Столбец {j + 1}: {averages[j]:F2}\n";
            }

            int[] maxValues = Max(array);
            int[] minValues = Min(array);

            result += "\nМаксимумы каждой строки:\n";
            for (int i = 0; i < maxValues.Length; i++)
            {
                result += $"Строка {i + 1}: {maxValues[i]}\n";
            }

            result += "\nМинимумы каждой строки:\n";
            for (int i = 0; i < minValues.Length; i++)
            {
                result += $"Строка {i + 1}: {minValues[i]}\n";
            }

            return result;
        }
        public (string Original, string Modified) CalculateA()
        {
            string original = "Исходная матрица:\n";
            original += MatrixToString(array);
            string modified = $"";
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