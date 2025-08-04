using System;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace TerminalSolution.Classes.TW16Classes
{
    public class TW16Calculator3
    {
        private readonly string fPath;
        private readonly string gPath;

        public TW16Calculator3()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            Directory.CreateDirectory(Path.Combine(baseDir, "TextFiles", "TW16TextFiles"));

            fPath = Path.Combine(baseDir, "TextFiles", "TW16TextFiles", "TW16Task3FileF.txt");
            gPath = Path.Combine(baseDir, "TextFiles", "TW16TextFiles", "TW16Task3FileG.txt");
        }

        public string ProcessFiles()
        {
            try
            {
                var random = new Random();
                var numbers = Enumerable.Range(0, 20)
                    .Select(_ => random.Next(1, 100))
                    .ToList();

                for (int i = 0; i < 5; i++)
                {
                    numbers[random.Next(numbers.Count)] = (int)Math.Pow(random.Next(1, 10), 2);
                }

                File.WriteAllLines(fPath, numbers.Select(n => n.ToString()));

                var squares = numbers.Where(n =>
                {
                    int sqrt = (int)Math.Sqrt(n);
                    return sqrt * sqrt == n;
                }).ToList();

                File.WriteAllLines(gPath, squares.Select(n => n.ToString()));

                OpenFile(fPath);
                OpenFile(gPath);

                return $"Файлы созданы:\nF: {fPath}\nG: {gPath}\n" +
                       $"Исходные числа: {string.Join(", ", numbers)}\n" +
                       $"Точные квадраты: {string.Join(", ", squares)}";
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