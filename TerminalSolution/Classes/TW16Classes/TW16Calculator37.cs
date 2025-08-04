using System;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace TerminalSolution.Classes.TW16Classes
{
    public class TW16Calculator37
    {
        private readonly string fPath;
        private readonly string gPath;

        public TW16Calculator37()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            Directory.CreateDirectory(Path.Combine(baseDir, "TextFiles", "TW16TextFiles"));
            fPath = Path.Combine(baseDir, "TextFiles", "TW16TextFiles", "TW16Task37FileF.txt");
            gPath = Path.Combine(baseDir, "TextFiles", "TW16TextFiles", "TW16Task37FileG.txt");
        }

        public string ProcessFiles()
        {
            try
            {
                var random = new Random();
                var matricesF = Enumerable.Range(0, 5).Select(_ => GenerateMatrix(3, 3, random)).ToList();
                var matricesG = Enumerable.Range(0, 3).Select(_ => GenerateMatrix(3, 3, random)).ToList();

                int minCount = Math.Min(matricesF.Count, matricesG.Count);
                for (int i = 0; i < minCount; i += 2)
                {
                    if (i + 1 < minCount)
                    {
                        var temp = matricesF[i + 1];
                        matricesF[i + 1] = matricesG[i + 1];
                        matricesG[i + 1] = temp;
                    }
                }

                File.WriteAllText(fPath, string.Join("\n\n", matricesF.Select(MatrixToString)));
                File.WriteAllText(gPath, string.Join("\n\n", matricesG.Select(MatrixToString)));

                OpenFile(fPath);
                OpenFile(gPath);

                return $"Файлы созданы:\nF: {fPath}\nG: {gPath}";
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка: {ex.Message}");
            }
        }

        private int[][] GenerateMatrix(int rows, int cols, Random random)
        {
            return Enumerable.Range(0, rows).Select(_ => Enumerable.Range(0, cols).Select(__ => random.Next(0, 10)).ToArray()).ToArray();
        }

        private string MatrixToString(int[][] matrix)
        {
            return string.Join("\n", matrix.Select(row => string.Join(" ", row)));
        }

        private void OpenFile(string path)
        {
            try
            {
                if (File.Exists(path))
                {
                    Process.Start(new ProcessStartInfo { FileName = path, UseShellExecute = true });
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Не удалось открыть файл: {ex.Message}");
            }
        }
    }
}