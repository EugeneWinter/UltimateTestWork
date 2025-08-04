using System;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace TerminalSolution.Classes.TW16Classes
{
    public class TW16Calculator1
    {
        private readonly string fPath;

        public TW16Calculator1()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            Directory.CreateDirectory(Path.Combine(baseDir, "TextFiles", "TW16TextFiles"));

            fPath = Path.Combine(baseDir, "TextFiles", "TW16TextFiles", "TW16Task1FileF.txt");
        }

        public string CalculateProduct()
        {
            try
            {
                var random = new Random();
                var numbers = Enumerable.Range(0, 10)
                    .Select(_ => Math.Round(random.NextDouble() * 10, 2))
                    .ToList();

                File.WriteAllLines(fPath, numbers.Select(n => n.ToString()));

                double product = numbers.Aggregate(1.0, (acc, num) => acc * num);

                OpenFile(fPath);

                return $"Сгенерированы новые числа в файле: {fPath}\n" +
                       $"Числа: {string.Join(", ", numbers)}\n" +
                       $"Произведение компонент файла: {Math.Round(product, 4)}";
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