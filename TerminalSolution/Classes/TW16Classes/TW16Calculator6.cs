using System;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace TerminalSolution.Classes.TW16Classes
{
    public class TW16Calculator6
    {
        private readonly string _filePath;

        public TW16Calculator6()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string textFilesDir = Path.Combine(baseDir, "TextFiles", "TW16TextFiles");
            Directory.CreateDirectory(textFilesDir);
            _filePath = Path.Combine(textFilesDir, "TW16Task6FileF.txt");
        }

        public string Calculate()
        {
            try
            {
                var random = new Random();
                var numbers = Enumerable.Range(0, 10)
                    .Select(_ => Math.Round(random.NextDouble() * 20 - 10, 2))
                    .ToList();

                File.WriteAllLines(_filePath, numbers.Select(n => n.ToString()));

                double sum = numbers.Sum();
                double product = numbers.Aggregate(1.0, (acc, num) => acc * num);
                double absSum = Math.Abs(sum);
                double squaredProduct = product * product;

                OpenFile(_filePath);

                return $"Числа: {string.Join(", ", numbers)}\n" +
                       $"Модуль суммы: {absSum:F4}\n" +
                       $"Квадрат произведения: {squaredProduct:F4}";
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка в задании 6: {ex.Message}");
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