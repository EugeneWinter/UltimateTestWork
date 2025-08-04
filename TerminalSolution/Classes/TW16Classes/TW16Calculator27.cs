using System;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace TerminalSolution.Classes.TW16Classes
{
    public class TW16Calculator27
    {
        private readonly string fPath;

        public TW16Calculator27()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            Directory.CreateDirectory(Path.Combine(baseDir, "TextFiles", "TW16TextFiles"));
            fPath = Path.Combine(baseDir, "TextFiles", "TW16TextFiles", "TW16Task27File.txt");
        }

        public string ProcessFile()
        {
            try
            {
                var random = new Random();
                var numbers = Enumerable.Range(0, 20)
                    .Select(_ => random.Next(1, 50)).ToList();

                File.WriteAllLines(fPath, numbers.Select(n => n.ToString()));

                int count = numbers.Count(n => n % 2 != 0 && numbers.Contains(n * 2));

                OpenFile(fPath);

                return $"Файл создан: {fPath}\nКоличество удвоенных нечётных чисел: {count}";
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