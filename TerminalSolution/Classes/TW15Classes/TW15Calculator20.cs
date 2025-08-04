using System.Text;

namespace TerminalSolution.Classes.TW15Classes
{
    public class TW15Calculator20
    {
        private char[,] array;

        public TW15Calculator20()
        {
            array = new char[3, 4];
            InputArray();
        }

        public (string Original, string Modified) CalculateA()
        {
            int count = 0;
            StringBuilder matrixBuilder = new StringBuilder("Матрица:\n");

            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    matrixBuilder.Append($"{array[i, j]} ");
                    if (array[i, j] == '@') count++;
                }
                matrixBuilder.AppendLine();
            }

            string original = matrixBuilder.ToString();
            string modified = $"Количество символов '@': {count}";

            return (original, modified);
        }

        private void InputArray()
        {
            Random random = new Random();
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    array[i, j] = (char)random.Next(32, 127);
                }
            }
        }
    }
}