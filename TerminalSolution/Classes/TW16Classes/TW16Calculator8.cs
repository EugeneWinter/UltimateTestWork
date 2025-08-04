using System;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace TerminalSolution.Classes.TW16Classes
{
    public class TW16Calculator8
    {
        private readonly string _filePath;

        public TW16Calculator8()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string textFilesDir = Path.Combine(baseDir, "TextFiles", "TW16TextFiles");
            Directory.CreateDirectory(textFilesDir);
            _filePath = Path.Combine(textFilesDir, "TW16Task8FileF.txt");
        }

        public string CountEvenNumbers()
        {
            try
            {
                var random = new Random();
                var numbers = Enumerable.Range(0, 20)
                    .Select(_ => random.Next(-100, 101))
                    .ToList();

                File.WriteAllLines(_filePath, numbers.Select(n => n.ToString()));

                int evenCount = numbers.Count(n => n % 2 == 0);
                var evenNumbers = numbers.Where(n => n % 2 == 0).ToList();

                OpenFile(_filePath);

                return $"Все числа: {string.Join(", ", numbers)}\n" +
                       $"Чётные числа: {string.Join(", ", evenNumbers)}\n" +
                       $"Количество чётных: {evenCount}";
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка в задании 8: {ex.Message}");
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