using System;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace TerminalSolution.Classes.TW16Classes
{
    public class TW16Calculator2
    {
        private readonly string fPath;
        private readonly string gPath;
        private readonly string hPath;

        public TW16Calculator2()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            Directory.CreateDirectory(Path.Combine(baseDir, "TextFiles", "TW16TextFiles"));

            fPath = Path.Combine(baseDir, "TextFiles", "TW16TextFiles", "TW16Task2FileF.txt");
            gPath = Path.Combine(baseDir, "TextFiles", "TW16TextFiles", "TW16Task2FileG.txt");
            hPath = Path.Combine(baseDir, "TextFiles", "TW16TextFiles", "TW16Task2FileH.txt");
        }

        public string ProcessFiles()
        {
            try
            {
                var random = new Random();

                int count = random.Next(4, 10) * 2;
                var numbers = Enumerable.Range(0, count / 2)
                    .Select(_ => random.Next(1, 100))
                    .Concat(Enumerable.Range(0, count / 2).Select(_ => -random.Next(1, 100)))
                    .OrderBy(_ => random.Next())
                    .ToList();

                File.WriteAllLines(fPath, numbers.Select(n => n.ToString()));

                var positive = numbers.Where(n => n > 0);
                var negative = numbers.Where(n => n < 0);

                File.WriteAllLines(gPath, positive.Concat(negative).Select(n => n.ToString()));
                File.WriteAllText(hPath, "Вспомогательный файл (не используется)");

                OpenFile(fPath);
                OpenFile(gPath);

                return $"Файлы созданы:\nF: {fPath}\nG: {gPath}\n" +
                       $"Исходные числа: {string.Join(", ", numbers)}\n" +
                       $"Результат в G: {string.Join(", ", positive.Concat(negative))}";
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