namespace TerminalSolution.Classes.TW13Classes
{
    public class TW13Calculator13
    {
        public (string Original, string Modified) Calculate(string binaryNumber)
        {
            char[] binaryArray = binaryNumber.ToCharArray();

            for (int i = 0; i < 2; i++)
            {
                char first = binaryArray[0];
                for (int j = 0; j < binaryArray.Length - 1; j++)
                {
                    binaryArray[j] = binaryArray[j + 1];
                }
                binaryArray[binaryArray.Length - 1] = first;
            }

            string originalBinary = new string(binaryNumber.ToCharArray());
            string shiftedBinary = new string(binaryArray);

            int originalDecimal = Convert.ToInt32(originalBinary, 2);
            int shiftedDecimal = Convert.ToInt32(shiftedBinary, 2);

            int difference = originalDecimal - shiftedDecimal;

            string original = $"Исходное двоичное число: {originalBinary}\n" +
                             $"Исходное десятичное число: {originalDecimal}";
            string modified = $"Число после сдвига: {shiftedBinary}\n" +
                             $"Десятичное число после сдвига: {shiftedDecimal}\n" +
                             $"Разность: {difference}";

            return (original, modified);
        }
    }
}