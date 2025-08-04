namespace TerminalSolution.Classes.TW12Classes
{
    public class TW12Calculator5
    {
        private int[,] array;
        private int rows;
        private int cols;

        public TW12Calculator5()
        {
            Random random = new Random();
            rows = random.Next(3, 6);
            cols = random.Next(3, 6);
            array = GenerateRandomArray(rows, cols);
        }

        private int[,] GenerateRandomArray(int rows, int cols)
        {
            Random random = new Random();
            int[,] array = new int[rows, cols];
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    array[i, j] = random.Next(-100, 100);
                }
            }
            return array;
        }

        public (string Original, string Modified) CalculateA()
        {
            string original = "Исходный массив:\n";
            original += ArrayToString(array);

            int[,] bubbleSorted = (int[,])array.Clone();
            BubbleSort(bubbleSorted);

            int[,] insertionSorted = (int[,])array.Clone();
            InsertionSort(insertionSorted);

            int[,] selectionSorted = (int[,])array.Clone();
            SelectionSort(selectionSorted);

            string modified = "Массив после сортировки пузырьком:\n";
            modified += ArrayToString(bubbleSorted) + "\n";

            modified += "Массив после сортировки вставками:\n";
            modified += ArrayToString(insertionSorted) + "\n";

            modified += "Массив после сортировки выбором:\n";
            modified += ArrayToString(selectionSorted);

            return (original, modified);
        }

        //пузырёк
        private void BubbleSort(int[,] array)
        {
            int totalElements = array.GetLength(0) * array.GetLength(1);
            for (int i = 0; i < totalElements - 1; i++)
            {
                for (int j = 0; j < totalElements - 1 - i; j++)
                {
                    int row1 = j / array.GetLength(1);
                    int col1 = j % array.GetLength(1);
                    int row2 = (j + 1) / array.GetLength(1);
                    int col2 = (j + 1) % array.GetLength(1);

                    if (array[row1, col1] > array[row2, col2])
                    {
                        int temp = array[row1, col1];
                        array[row1, col1] = array[row2, col2];
                        array[row2, col2] = temp;
                    }
                }
            }
        }

        //вставки
        private void InsertionSort(int[,] array)
        {
            int totalElements = array.GetLength(0) * array.GetLength(1);
            for (int i = 1; i < totalElements; i++)
            {
                int currentRow = i / array.GetLength(1);
                int currentCol = i % array.GetLength(1);
                int currentValue = array[currentRow, currentCol];
                int j = i - 1;

                while (j >= 0 && array[j / array.GetLength(1), j % array.GetLength(1)] > currentValue)
                {
                    array[(j + 1) / array.GetLength(1), (j + 1) % array.GetLength(1)] = array[j / array.GetLength(1), j % array.GetLength(1)];
                    j--;
                }
                array[(j + 1) / array.GetLength(1), (j + 1) % array.GetLength(1)] = currentValue;
            }
        }

        //выбор
        private void SelectionSort(int[,] array)
        {
            int totalElements = array.GetLength(0) * array.GetLength(1);
            for (int i = 0; i < totalElements - 1; i++)
            {
                int minIndex = i;
                for (int j = i + 1; j < totalElements; j++)
                {
                    int row1 = minIndex / array.GetLength(1);
                    int col1 = minIndex % array.GetLength(1);
                    int row2 = j / array.GetLength(1);
                    int col2 = j % array.GetLength(1);

                    if (array[row2, col2] < array[row1, col1])
                    {
                        minIndex = j;
                    }
                }

                int rowI = i / array.GetLength(1);
                int colI = i % array.GetLength(1);
                int rowMin = minIndex / array.GetLength(1);
                int colMin = minIndex % array.GetLength(1);

                int temp = array[rowI, colI];
                array[rowI, colI] = array[rowMin, colMin];
                array[rowMin, colMin] = temp;
            }
        }

        private string ArrayToString(int[,] array)
        {
            string result = "";
            for (int i = 0; i < array.GetLength(0); i++)
            {
                for (int j = 0; j < array.GetLength(1); j++)
                {
                    result += $"{array[i, j],6}";
                }
                result += "\n";
            }
            return result;
        }
    }
}