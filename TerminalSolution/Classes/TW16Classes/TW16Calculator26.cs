using System;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace TerminalSolution.Classes.TW16Classes
{
    public class TW16Calculator26
    {
        private readonly string fPath;

        public TW16Calculator26()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            Directory.CreateDirectory(Path.Combine(baseDir, "TextFiles", "TW16TextFiles"));
            fPath = Path.Combine(baseDir, "TextFiles", "TW16TextFiles", "TW16Task26File.txt");
        }

        public string CalculateCubeDifference()
        {
            try
            {
                var random = new Random();
                var numbers = Enumerable.Range(0, 10)
                    .Select(_ => random.NextDouble() * 100).ToList();

                File.WriteAllLines(fPath, numbers.Select(n => n.ToString("F2")));

                double difference = numbers.Aggregate((a, b) => Math.Pow(a, 3) - Math.Pow(b, 3));

                OpenFile(fPath);

                return $"Файл создан и открыт: {fPath}\n" +
                       $"Разность кубов: {difference:F2}";
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка: {ex.Message}");
            }
        }

        private void OpenFile(string path)
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = path,
                UseShellExecute = true
            });
        }
    }
}