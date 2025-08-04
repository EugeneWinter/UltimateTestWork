using System;

namespace TerminalSolution.Classes.TW15Classes
{
    public class TW15Calculator22
    {
        public (string Original, string Modified) CalculateA(string inputText)
        {
            if (string.IsNullOrWhiteSpace(inputText))
            {
                throw new Exception("Входная строка не может быть пустой");
            }

            string[] inputValues = inputText.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            if (inputValues.Length != 12)
            {
                throw new Exception($"Ошибка: требуется ввести 12 символов. Вы ввели {inputValues.Length}.");
            }

            char[] originalArray = new char[12];
            char[] modifiedArray = new char[12];

            for (int i = 0; i < 12; i++)
            {
                originalArray[i] = char.Parse(inputValues[i]);
                modifiedArray[i] = (char)(originalArray[i] * 2);
            }

            string original = "Исходный массив:\n" + string.Join(", ", originalArray);
            string modified = "Массив с удвоенными кодами:\n" + string.Join(", ", modifiedArray);

            return (original, modified);
        }
    }
}