using System;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace TerminalSolution.Classes.TW16Classes
{
    public class TW16Calculator30
    {
        private readonly string fPath;
        private readonly string gPath;
        private readonly string hPath;

        public TW16Calculator30()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            Directory.CreateDirectory(Path.Combine(baseDir, "TextFiles", "TW16TextFiles"));

            fPath = Path.Combine(baseDir, "TextFiles", "TW16TextFiles", "TW16Task30FileF.txt");
            gPath = Path.Combine(baseDir, "TextFiles", "TW16TextFiles", "TW16Task30FileG.txt");
            hPath = Path.Combine(baseDir, "TextFiles", "TW16TextFiles", "TW16Task30FileH.txt");
        }

        public string ProcessFile()
        {
            try
            {
                var random = new Random();
                var positive = Enumerable.Range(1, 10).Select(_ => random.Next(1, 100)).ToList();
                var negative = Enumerable.Range(1, 10).Select(_ => -random.Next(1, 100)).ToList();
                var numbers = positive.Concat(negative).OrderBy(_ => random.Next()).ToList();

                File.WriteAllLines(fPath, numbers.Select(n => n.ToString()));

                var odds = numbers.Where(n => n % 2 != 0).ToList();
                var evens = numbers.Where(n => n % 2 == 0).ToList();
                var result = odds.Concat(evens).ToList();

                File.WriteAllLines(gPath, result.Select(n => n.ToString()));
                File.WriteAllLines(hPath, numbers.Select(n => n.ToString()));

                OpenFile(fPath);
                OpenFile(gPath);
                OpenFile(hPath);

                return $"Файлы созданы:\nF: {fPath}\nG: {gPath}\nH: {hPath}";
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