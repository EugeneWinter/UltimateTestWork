using System;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace TerminalSolution.Classes.TW16Classes
{
    public class TW16Calculator7
    {
        private readonly string _filePath;

        public TW16Calculator7()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string textFilesDir = Path.Combine(baseDir, "TextFiles", "TW16TextFiles");
            Directory.CreateDirectory(textFilesDir);
            _filePath = Path.Combine(textFilesDir, "TW16Task7FileF.txt");
        }

        public string CalculateDifference()
        {
            try
            {
                var random = new Random();
                var numbers = Enumerable.Range(0, 10)
                    .Select(_ => Math.Round(random.NextDouble() * 100, 2))
                    .ToList();

                File.WriteAllLines(_filePath, numbers.Select(n => n.ToString()));

                double first = numbers.First();
                double last = numbers.Last();
                double difference = first - last;

                OpenFile(_filePath);

                return $"Числа: {string.Join(", ", numbers)}\n" +
                       $"Первое число: {first}\n" +
                       $"Последнее число: {last}\n" +
                       $"Разность: {difference:F2}";
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка в задании 7: {ex.Message}");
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