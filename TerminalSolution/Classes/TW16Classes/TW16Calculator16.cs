using System;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace TerminalSolution.Classes.TW16Classes
{
    public class TW16Calculator16
    {
        private readonly string _filePath;

        public TW16Calculator16()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string textFilesDir = Path.Combine(baseDir, "TextFiles", "TW16TextFiles");
            Directory.CreateDirectory(textFilesDir);
            _filePath = Path.Combine(textFilesDir, "TW16Task16FileF.txt");
        }

        public string FindSpringDates()
        {
            try
            {
                var random = new Random();
                var years = Enumerable.Range(2010, 10).ToList();
                var dates = new System.Collections.Generic.List<string>();

                dates.Add($"{years[random.Next(years.Count)]}.{random.Next(3, 6)}.{random.Next(1, 29)}");

                for (int i = 0; i < 14; i++)
                {
                    int year = years[random.Next(years.Count)];
                    int month = random.Next(1, 13);
                    dates.Add($"{year}.{month}.{random.Next(1, 29)}");
                }

                dates = dates.OrderBy(_ => random.Next()).ToList();

                File.WriteAllLines(_filePath, dates);

                var springDates = dates
                    .Where(d => {
                        int month = int.Parse(d.Split('.')[1]);
                        return month >= 3 && month <= 5;
                    })
                    .ToList();

                OpenFile(_filePath);

                return $"Все даты: {string.Join(", ", dates)}\n" +
                       $"Весенние даты: {(springDates.Any() ? string.Join(", ", springDates) : "отсутствуют")}";
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка в задании 16: {ex.Message}");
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