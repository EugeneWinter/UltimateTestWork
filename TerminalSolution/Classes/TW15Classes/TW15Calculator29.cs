public class TW15Calculator29
{
    private string[] array;

    public TW15Calculator29()
    {
    }

    public (string Original, string Modified) CalculateA(string inputText)
    {
        if (string.IsNullOrWhiteSpace(inputText))
        {
            throw new Exception("Входной текст не может быть пустым");
        }

        array = inputText.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        string original = "Исходный массив:\n" + string.Join(", ", array);
        var sortedArray = array.OrderBy(x => x).ToArray();
        string modified = "Отсортированный массив:\n" + string.Join(", ", sortedArray);

        return (original, modified);
    }
}