using System;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace TerminalSolution.Classes.TW16Classes
{
    public class TW16Calculator23
    {
        private readonly string fPath;
        private readonly string gPath;
        private readonly string hPath;

        public TW16Calculator23()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            Directory.CreateDirectory(Path.Combine(baseDir, "TextFiles", "TW16TextFiles"));

            fPath = Path.Combine(baseDir, "TextFiles", "TW16TextFiles", "TW16Task23FileF.txt");
            gPath = Path.Combine(baseDir, "TextFiles", "TW16TextFiles", "TW16Task23FileG.txt");
            hPath = Path.Combine(baseDir, "TextFiles", "TW16TextFiles", "TW16Task23FileH.txt");
        }

        public string ProcessFile()
        {
            try
            {
                var random = new Random();

                var numbers = Enumerable.Range(1, 6)
                    .Select(x => random.Next(1, 100))
                    .Concat(Enumerable.Range(1, 6).Select(x => -random.Next(1, 100)))
                    .OrderBy(_ => random.Next()).ToList();

                File.WriteAllLines(fPath, numbers.Select(n => n.ToString()));

                var result = new System.Collections.Generic.List<int> { numbers[0] };

                for (int i = 1; i < numbers.Count; i++)
                {
                    if (Math.Sign(numbers[i]) != Math.Sign(result.Last()))
                    {
                        result.Add(numbers[i]);
                    }
                }

                File.WriteAllLines(gPath, result.Select(n => n.ToString()));
                File.WriteAllLines(hPath, numbers.Select(n => n.ToString()));

                OpenFile(fPath);
                OpenFile(gPath);
                OpenFile(hPath);

                return $"Файлы созданы и открыты:\nF: {fPath}\nG: {gPath}\nH: {hPath}";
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