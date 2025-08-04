namespace TerminalSolution.Classes.TW12Classes
{
    public class TW12Calculator16
    {
        private int[,] array;
        private int size;

        public TW12Calculator16()
        {
            Random random = new Random();
            size = random.Next(3, 6);
            array = GenerateRandomMatrix(size);
        }

        private int[,] GenerateRandomMatrix(int size)
        {
            Random random = new Random();
            int[,] matrix = new int[size, size];
            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    matrix[i, j] = random.Next(0, 101);
                }
            }
            return matrix;
        }

        public (string Original, string Modified) CalculateA()
        {
            string original = "Исходная матрица:\n";
            original += MatrixToString(array);

            bool isSymmetric = Calculate(array);

            string modified = $"Матрица {(isSymmetric ? "симметрична" : "не симметрична")} относительно главной диагонали.";
            return (original, modified);
        }

        private bool Calculate(int[,] array)
        {
            for (int i = 0; i < array.GetLength(0); i++)
            {
                for (int j = 0; j < array.GetLength(1); j++)
                {
                    if (array[i, j] != array[j, i])
                    {
                        return false;
                    }
                }
            }
            return true;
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

/*namespace TerminalSolution.Classes
{
    public class Calculator16(int size)
    {
        private int[,] array = new int[size, size];
        public int[,] InputArray()
        {
            Console.WriteLine($"Введите {array.Length} вещественных чисел через пробел:");
            string input = Console.ReadLine();

            if (input == null)
            {
                throw new Exception("Ошибка: ввод не был получен.");
            }

            string[] inputValues = input.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            if (inputValues.Length != size * size)
            {
                throw new Exception($"Ошибка: требуется ввести {size * size} чисел. Вы ввели {inputValues.Length}.");
            }

            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    if (!int.TryParse(inputValues[i], out array[i, j]))
                    {
                        throw new Exception($"Ошибка: '{inputValues[i]}' не является числом.");
                    }
                }

            }
            return array;
        }
        public bool Calculate(int[,] array)
        {
            bool a = true;
            for (int i = 0; i < array.GetLength(0); i++)
            {
                for (int j = 0; j < array.GetLength(1); j++)
                {
                    if (array[i, j] != array[j, i])
                    {
                        a = false;
                    }
                }
            }
            return a;
        }
    }
}*/