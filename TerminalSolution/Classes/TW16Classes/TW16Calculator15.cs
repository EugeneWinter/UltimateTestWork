using System;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace TerminalSolution.Classes.TW16Classes
{
    public class TW16Calculator15
    {
        private readonly string _filePath;

        public TW16Calculator15()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string textFilesDir = Path.Combine(baseDir, "TextFiles", "TW16TextFiles");
            Directory.CreateDirectory(textFilesDir);
            _filePath = Path.Combine(textFilesDir, "TW16Task15FileF.txt");
        }

        public string GetLastComponent()
        {
            try
            {
                var random = new Random();
                var numbers = Enumerable.Range(0, 10)
                    .Select(_ => Math.Round(random.NextDouble() * 100, 2))
                    .ToList();

                File.WriteAllLines(_filePath, numbers.Select(n => n.ToString()));

                double last = numbers.Last();

                OpenFile(_filePath);

                return $"Числа: {string.Join(", ", numbers)}\n" +
                       $"Последняя компонента: {last:F2}";
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка в задании 15: {ex.Message}");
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