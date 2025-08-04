public class TW15Calculator7
{
    private readonly char[] vowels = { 'а', 'е', 'ё', 'и', 'о', 'у', 'ы', 'э', 'ю', 'я' };

    public string CalculatorA(string inputText)
    {
        if (string.IsNullOrWhiteSpace(inputText))
        {
            throw new Exception("Ошибка: Входные данные не могут быть пустыми");
        }

        string[] inputValues = inputText.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        if (inputValues.Length != 15)
        {
            throw new Exception($"Ошибка: Требуется ввести 15 символов. Вы ввели {inputValues.Length}.");
        }

        char[] array = new char[15];
        for (int i = 0; i < array.Length; i++)
        {
            if (!char.TryParse(inputValues[i], out array[i]))
            {
                throw new Exception($"Ошибка: '{inputValues[i]}' не является символом.");
            }
        }

        int count = 0;
        foreach (char c in array)
        {
            if (Array.Exists(vowels, v => v == char.ToLower(c)))
            {
                count++;
            }
        }

        return $"Количество гласных русских букв: {count}";
    }
}