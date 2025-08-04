using System;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace TerminalSolution.Classes.TW16Classes
{
    public class TW16Calculator34
    {
        private readonly string fPath;
        private readonly string gPath;

        public TW16Calculator34()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            Directory.CreateDirectory(Path.Combine(baseDir, "TextFiles", "TW16TextFiles"));
            fPath = Path.Combine(baseDir, "TextFiles", "TW16TextFiles", "TW16Task34FileF.txt");
            gPath = Path.Combine(baseDir, "TextFiles", "TW16TextFiles", "TW16Task34FileG.txt");
        }

        public string ProcessFiles()
        {
            try
            {
                var random = new Random();
                var matricesF = Enumerable.Range(0, 5).Select(_ => GenerateMatrix(3, 3, random)).ToList();
                var matricesG = Enumerable.Range(0, 3).Select(_ => GenerateMatrix(3, 3, random)).ToList();

                var unique = matricesF.Where(mf => !matricesG.Any(mg => MatrixEquals(mf, mg))).ToList();
                matricesG.AddRange(unique);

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

        private bool MatrixEquals(int[][] a, int[][] b)
        {
            return a.Length == b.Length && a.SelectMany((row, i) => row.Select((val, j) => val == b[i][j])).All(x => x);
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