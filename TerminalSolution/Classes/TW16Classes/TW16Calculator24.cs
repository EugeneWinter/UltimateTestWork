using System;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace TerminalSolution.Classes.TW16Classes
{
    public class TW16Calculator24
    {
        private readonly string fPath;

        public TW16Calculator24()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            Directory.CreateDirectory(Path.Combine(baseDir, "TextFiles", "TW16TextFiles"));
            fPath = Path.Combine(baseDir, "TextFiles", "TW16TextFiles", "TW16Task24File.txt");
        }

        public string CountOddSquares()
        {
            try
            {
                var random = new Random();
                var numbers = Enumerable.Range(0, 20)
                    .Select(_ => random.Next(1, 100)).ToList();

                File.WriteAllLines(fPath, numbers.Select(n => n.ToString()));

                int count = numbers.Count(n => n % 2 != 0 && Math.Sqrt(n) % 1 == 0);

                OpenFile(fPath);

                return $"Файл создан и открыт: {fPath}\n" +
                       $"Количество квадратов нечётных чисел: {count}";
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