public class TW15Calculator2
{
    public (string Original, string Modified) CalculateA(string inputText)
    {
        if (string.IsNullOrWhiteSpace(inputText))
        {
            throw new Exception("Ошибка: Входные данные не могут быть пустыми");
        }

        string[] inputValues = inputText.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        if (inputValues.Length != 11)
        {
            throw new Exception($"Ошибка: Требуется ввести 11 символов. Вы ввели {inputValues.Length}.");
        }

        char[] array = new char[11];
        for (int i = 0; i < array.Length; i++)
        {
            if (!char.TryParse(inputValues[i], out array[i]))
            {
                throw new Exception($"Ошибка: '{inputValues[i]}' не является символом.");
            }
        }

        string original = "Исходный массив:\n" + string.Join(", ", array);

        for (int i = 0; i < array.Length; i++)
        {
            if (char.IsLower(array[i]))
            {
                array[i] = char.ToUpper(array[i]);
            }
        }

        string modified = "Измененный массив:\n" + string.Join(", ", array);
        return (original, modified);
    }
}