using System;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace TerminalSolution.Classes.TW16Classes
{
    public class TW16Calculator18
    {
        private readonly string _filePath;

        public TW16Calculator18()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string textFilesDir = Path.Combine(baseDir, "TextFiles", "TW16TextFiles");
            Directory.CreateDirectory(textFilesDir);
            _filePath = Path.Combine(textFilesDir, "TW16Task18FileF.txt");
        }

        public string FindMinEvenPosition()
        {
            try
            {
                var random = new Random();
                var numbers = Enumerable.Range(0, 10)
                    .Select(_ => Math.Round(random.NextDouble() * 100, 2))
                    .ToList();

                File.WriteAllLines(_filePath, numbers.Select(n => n.ToString()));

                double min = numbers
                    .Where((n, i) => i % 2 == 1)
                    .Min();

                OpenFile(_filePath);

                return $"Числа: {string.Join(", ", numbers)}\n" +
                       $"Наименьшее на чётных позициях: {min:F2}";
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка в задании 18: {ex.Message}");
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