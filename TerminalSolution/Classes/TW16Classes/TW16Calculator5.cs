using System;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace TerminalSolution.Classes.TW16Classes
{
    public class TW16Calculator5
    {
        private readonly string fPath;

        public TW16Calculator5()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            Directory.CreateDirectory(Path.Combine(baseDir, "TextFiles", "TW16TextFiles"));

            fPath = Path.Combine(baseDir, "TextFiles", "TW16TextFiles", "TW16Task5FileF.txt");
        }

        public string FindYearWithMostDates()
        {
            try
            {
                var random = new Random();
                var years = Enumerable.Range(2010, 10).ToList();

                int busyYear = years[random.Next(years.Count)];
                var dates = new System.Collections.Generic.List<string>();

                for (int i = 0; i < 15; i++)
                {
                    int year = random.Next(10) > 3 ? busyYear : years[random.Next(years.Count)];
                    int month = random.Next(1, 13);
                    dates.Add($"{year}.{month}");
                }

                File.WriteAllLines(fPath, dates);

                var yearGroups = dates
                    .Select(d => int.Parse(d.Split('.')[0]))
                    .GroupBy(y => y)
                    .OrderByDescending(g => g.Count())
                    .First();

                OpenFile(fPath);

                return $"Файл создан: {fPath}\n" +
                       $"Все даты: {string.Join(", ", dates)}\n" +
                       $"Год с наибольшим количеством дат: {yearGroups.Key}\n" +
                       $"Количество дат: {yearGroups.Count()}";
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка: {ex.Message}");
            }
        }

        private void OpenFile(string path)
        {
            try
            {
                if (File.Exists(path))
                {
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = path,
                        UseShellExecute = true
                    });
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Не удалось открыть файл: {ex.Message}");
            }
        }
    }
}