using System;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace TerminalSolution.Classes.TW16Classes
{
    public class TW16Calculator14
    {
        private readonly string _filePath;

        public TW16Calculator14()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string textFilesDir = Path.Combine(baseDir, "TextFiles", "TW16TextFiles");
            Directory.CreateDirectory(textFilesDir);
            _filePath = Path.Combine(textFilesDir, "TW16Task14FileF.txt");
        }

        public string FindMaxAbsoluteEvenPosition()
        {
            try
            {
                var random = new Random();
                var numbers = Enumerable.Range(0, 10)
                    .Select(_ => Math.Round(random.NextDouble() * 20 - 10, 2))
                    .ToList();

                File.WriteAllLines(_filePath, numbers.Select(n => n.ToString()));

                double maxAbs = numbers
                    .Where((n, i) => i % 2 == 1)
                    .Max(n => Math.Abs(n));

                OpenFile(_filePath);

                return $"Числа: {string.Join(", ", numbers)}\n" +
                       $"Наибольший модуль на чётных позициях: {maxAbs:F2}";
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка в задании 14: {ex.Message}");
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