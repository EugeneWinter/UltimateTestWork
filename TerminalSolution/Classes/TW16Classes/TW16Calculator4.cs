using System;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace TerminalSolution.Classes.TW16Classes
{
    public class TW16Calculator4
    {
        private readonly string fPath;

        public TW16Calculator4()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            Directory.CreateDirectory(Path.Combine(baseDir, "TextFiles", "TW16TextFiles"));

            fPath = Path.Combine(baseDir, "TextFiles", "TW16TextFiles", "TW16Task4FileF.txt");
        }

        public string CalculateMinMaxSum()
        {
            try
            {
                var random = new Random();
                var numbers = Enumerable.Range(0, 10)
                    .Select(_ => Math.Round(random.NextDouble() * 100 - 50, 2))
                    .ToList();

                File.WriteAllLines(fPath, numbers.Select(n => n.ToString()));

                double min = numbers.Min();
                double max = numbers.Max();
                double sum = min + max;

                OpenFile(fPath);

                return $"Файл создан: {fPath}\n" +
                       $"Числа: {string.Join(", ", numbers)}\n" +
                       $"Наименьшее: {min}\n" +
                       $"Наибольшее: {max}\n" +
                       $"Сумма: {sum}";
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