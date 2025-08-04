public class TW15Calculator4
{
    public (string Original, string Modified) CalculateA(string inputText)
    {
        if (string.IsNullOrWhiteSpace(inputText))
        {
            throw new Exception("Ошибка: Входные данные не могут быть пустыми");
        }

        string[] inputValues = inputText.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        if (inputValues.Length != 10)
        {
            throw new Exception($"Ошибка: Требуется ввести 10 символов. Вы ввели {inputValues.Length}.");
        }

        char[] array = new char[10];
        for (int i = 0; i < array.Length; i++)
        {
            if (!char.TryParse(inputValues[i], out array[i]))
            {
                throw new Exception($"Ошибка: '{inputValues[i]}' не является символом.");
            }
        }

        string original = "Исходный массив:\n" + string.Join(", ", array);

        // Replace character before lowercase Latin with space
        for (int i = 1; i < array.Length; i++)
        {
            if (array[i] >= 'a' && array[i] <= 'z')
            {
                array[i] = ' ';
            }
        }

        string modified = "Измененный массив:\n" + string.Join(", ", array);
        return (original, modified);
    }
}