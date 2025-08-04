namespace TerminalSolution.Classes.TW12Classes
{
    public class TW12Calculator2
    {
        private string[] surnames;
        private double[] results;

        public TW12Calculator2()
        {
            surnames = GenerateRandomSurnames();
            results = GenerateRandomResults();
        }

        private string[] GenerateRandomSurnames()
        {
            string[] possibleSurnames = { "Зимин", "Магеров", "Павлюхин", "Калганов", "Саурин", "Головин", "Ищенко", "Кротов", "Олейнич", "Федоренко" };
            Random random = new Random();
            return Enumerable.Range(0, 10)
                            .Select(i => possibleSurnames[random.Next(possibleSurnames.Length)])
                            .ToArray();
        }

        private double[] GenerateRandomResults()
        {
            Random random = new Random();
            return Enumerable.Range(0, 10)
                            .Select(i => 10 + random.NextDouble() * 5)
                            .ToArray();
        }

        public (string Original, string Modified) CalculateA()
        {
            string original = "Исходные данные:\n";
            for (int i = 0; i < surnames.Length; i++)
            {
                original += $"{surnames[i]}: {results[i]:F2} сек\n";
            }

            var sortedResults = results
                .Select((result, index) => new { Surname = surnames[index], Result = result })
                .OrderBy(r => r.Result)
                .Take(4)
                .ToList();

            string modified = "Команда из 4 лучших бегунов:\n";
            foreach (var runner in sortedResults)
            {
                modified += $"{runner.Surname}: {runner.Result:F2} сек\n";
            }

            return (original, modified);
        }
    }
}