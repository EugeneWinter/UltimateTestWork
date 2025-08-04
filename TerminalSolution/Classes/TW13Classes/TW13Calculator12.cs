namespace TerminalSolution.Classes.TW13Classes
{
    public class TW13Calculator12
    {
        public (string Original, string Modified) Calculate(int[] array)
        {
            var duplicate = array.GroupBy(x => x)
                                 .FirstOrDefault(g => g.Count() == 2)
                                 ?.Key;

            if (duplicate == null)
            {
                return ("Исходный массив:\n" + string.Join(", ", array),
                        "Ошибка: в массиве нет двух одинаковых элементов.");
            }

            var indices = array.Select((value, index) => new { value, index })
                               .Where(x => x.value == duplicate)
                               .Select(x => x.index)
                               .ToArray();

            string original = "Исходный массив:\n" + string.Join(", ", array);
            string modified = $"Дублирующийся элемент: {duplicate}\n" +
                              $"Индексы: {indices[0]} и {indices[1]}";

            return (original, modified);
        }
    }
}