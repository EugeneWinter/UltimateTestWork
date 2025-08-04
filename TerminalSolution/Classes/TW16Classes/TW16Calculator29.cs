using System;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace TerminalSolution.Classes.TW16Classes
{
    public class TW16Calculator29
    {
        private readonly string fPath;

        public TW16Calculator29()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            Directory.CreateDirectory(Path.Combine(baseDir, "TextFiles", "TW16TextFiles"));
            fPath = Path.Combine(baseDir, "TextFiles", "TW16TextFiles", "TW16Task29File.txt");
        }

        public string FindEarliestDate()
        {
            try
            {
                var random = new Random();
                var startDate = new DateTime(2000, 1, 1);
                int range = (DateTime.Today - startDate).Days;

                var dates = Enumerable.Range(0, 10)
                    .Select(_ => startDate.AddDays(random.Next(range)))
                    .ToList();

                File.WriteAllLines(fPath, dates.Select(d => d.ToString("dd.MM.yyyy")));

                DateTime earliestDate = dates.Min();

                OpenFile(fPath);

                return $"Файл создан: {fPath}\nСамая ранняя дата: {earliestDate:dd.MM.yyyy}";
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