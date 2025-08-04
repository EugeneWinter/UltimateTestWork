using System;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace TerminalSolution.Classes.TW16Classes
{
    public class TW16Calculator39
    {
        private readonly string fPath;
        private readonly string gPath;

        public TW16Calculator39()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            Directory.CreateDirectory(Path.Combine(baseDir, "TextFiles", "TW16TextFiles"));
            fPath = Path.Combine(baseDir, "TextFiles", "TW16TextFiles", "TW16Task39FileF.txt");
            gPath = Path.Combine(baseDir, "TextFiles", "TW16TextFiles", "TW16Task39FileG.txt");
        }

        public string ProcessFile()
        {
            try
            {
                var random = new Random();
                var matrices = Enumerable.Range(0, 5).Select(_ => GenerateMatrix(3, 3, random)).ToList();
                var filtered = matrices.Where(m => GetDiagonalSum(m) % 2 != 0).ToList();

                File.WriteAllText(fPath, string.Join("\n\n", matrices.Select(m => MatrixToString(ReplaceWithTransposed(m, GetDiagonalSum(m) % 2 != 0)))));
                File.WriteAllText(gPath, string.Join("\n\n", filtered.Select(MatrixToString)));

                OpenFile(fPath);
                OpenFile(gPath);

                return $"Файлы созданы:\nF: {fPath}\nG: {gPath}";
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка: {ex.Message}");
            }
        }

        private int GetDiagonalSum(int[][] matrix)
        {
            return Enumerable.Range(0, matrix.Length).Sum(i => matrix[i][i]);
        }

        private int[][] ReplaceWithTransposed(int[][] matrix, bool condition)
        {
            if (!condition) return matrix;
            return Enumerable.Range(0, matrix[0].Length).Select(i => Enumerable.Range(0, matrix.Length).Select(j => matrix[j][i]).ToArray()).ToArray();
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