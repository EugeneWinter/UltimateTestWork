using System;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace TerminalSolution.Classes.TW16Classes
{
    public class TW16Calculator28
    {
        private readonly string fPath;
        private readonly string gPath;
        private readonly string hPath;

        public TW16Calculator28()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            Directory.CreateDirectory(Path.Combine(baseDir, "TextFiles", "TW16TextFiles"));

            fPath = Path.Combine(baseDir, "TextFiles", "TW16TextFiles", "TW16Task28FileF.txt");
            gPath = Path.Combine(baseDir, "TextFiles", "TW16TextFiles", "TW16Task28FileG.txt");
            hPath = Path.Combine(baseDir, "TextFiles", "TW16TextFiles", "TW16Task28FileH.txt");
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

                var positives = numbers.Where(n => n > 0).ToList();
                var negatives = numbers.Where(n => n < 0).ToList();
                var result = new System.Collections.Generic.List<int>();

                for (int i = 0; i < numbers.Count / 4; i++)
                {
                    result.Add(positives[i * 2]);
                    result.Add(positives[i * 2 + 1]);
                    result.Add(negatives[i * 2]);
                    result.Add(negatives[i * 2 + 1]);
                }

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