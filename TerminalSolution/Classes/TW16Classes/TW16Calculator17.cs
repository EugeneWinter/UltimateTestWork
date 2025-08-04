using System;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace TerminalSolution.Classes.TW16Classes
{
    public class TW16Calculator17
    {
        private readonly string _sourceFilePath;
        private readonly string _destFilePath;

        public TW16Calculator17()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string textFilesDir = Path.Combine(baseDir, "TextFiles", "TW16TextFiles");
            Directory.CreateDirectory(textFilesDir);
            _sourceFilePath = Path.Combine(textFilesDir, "TW16Task17FileF.txt");
            _destFilePath = Path.Combine(textFilesDir, "TW16Task17FileG.txt");
        }

        public string FilterNumbers()
        {
            try
            {
                var random = new Random();
                var numbers = Enumerable.Range(0, 20)
                    .Select(_ => random.Next(-100, 101))
                    .ToList();

                File.WriteAllLines(_sourceFilePath, numbers.Select(n => n.ToString()));

                var filteredNumbers = numbers
                    .Where(n => n % 3 == 0 && n % 7 != 0)
                    .ToList();

                File.WriteAllLines(_destFilePath, filteredNumbers.Select(n => n.ToString()));

                OpenFile(_sourceFilePath);
                OpenFile(_destFilePath);

                return $"Исходные числа: {string.Join(", ", numbers)}\n" +
                       $"Числа, делящиеся на 3 и не делящиеся на 7: {string.Join(", ", filteredNumbers)}";
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка в задании 17: {ex.Message}");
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