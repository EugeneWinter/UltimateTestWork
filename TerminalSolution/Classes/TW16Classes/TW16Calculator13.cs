using System;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace TerminalSolution.Classes.TW16Classes
{
    public class TW16Calculator13
    {
        private readonly string _sourceFilePath;
        private readonly string _destFilePath;

        public TW16Calculator13()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string textFilesDir = Path.Combine(baseDir, "TextFiles", "TW16TextFiles");
            Directory.CreateDirectory(textFilesDir);
            _sourceFilePath = Path.Combine(textFilesDir, "TW16Task13FileF.txt");
            _destFilePath = Path.Combine(textFilesDir, "TW16Task13FileG.txt");
        }

        public string FilterEvenNumbers()
        {
            try
            {
                var random = new Random();
                var numbers = Enumerable.Range(0, 20)
                    .Select(_ => random.Next(-100, 101))
                    .ToList();

                File.WriteAllLines(_sourceFilePath, numbers.Select(n => n.ToString()));

                var evenNumbers = numbers.Where(n => n % 2 == 0).ToList();

                File.WriteAllLines(_destFilePath, evenNumbers.Select(n => n.ToString()));

                OpenFile(_sourceFilePath);
                OpenFile(_destFilePath);

                return $"Исходные числа: {string.Join(", ", numbers)}\n" +
                       $"Чётные числа: {string.Join(", ", evenNumbers)}";
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка в задании 13: {ex.Message}");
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