using System;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace TerminalSolution.Classes.TW16Classes
{
    public class TW16Calculator19
    {
        private readonly string _sourceFilePath;
        private readonly string _evenFilePath;
        private readonly string _oddFilePath;

        public TW16Calculator19()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string textFilesDir = Path.Combine(baseDir, "TextFiles", "TW16TextFiles");
            Directory.CreateDirectory(textFilesDir);
            _sourceFilePath = Path.Combine(textFilesDir, "TW16Task19FileF.txt");
            _evenFilePath = Path.Combine(textFilesDir, "TW16Task19FileG.txt");
            _oddFilePath = Path.Combine(textFilesDir, "TW16Task19FileH.txt");
        }

        public string SeparateEvenOdd()
        {
            try
            {
                var random = new Random();
                var numbers = Enumerable.Range(0, 20)
                    .Select(_ => random.Next(-50, 51))
                    .ToList();

                File.WriteAllLines(_sourceFilePath, numbers.Select(n => n.ToString()));

                var evenNumbers = numbers.Where(n => n % 2 == 0).ToList();
                var oddNumbers = numbers.Where(n => n % 2 != 0).ToList();

                File.WriteAllLines(_evenFilePath, evenNumbers.Select(n => n.ToString()));
                File.WriteAllLines(_oddFilePath, oddNumbers.Select(n => n.ToString()));

                OpenFile(_sourceFilePath);
                OpenFile(_evenFilePath);
                OpenFile(_oddFilePath);

                return $"Исходные числа: {string.Join(", ", numbers)}\n" +
                       $"Чётные числа: {string.Join(", ", evenNumbers)}\n" +
                       $"Нечётные числа: {string.Join(", ", oddNumbers)}";
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка в задании 19: {ex.Message}");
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