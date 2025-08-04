using System;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace TerminalSolution.Classes.TW16Classes
{
    public class TW16Calculator40
    {
        private readonly string fPath;
        private readonly string gPath;
        private readonly string hPath;

        public TW16Calculator40()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            Directory.CreateDirectory(Path.Combine(baseDir, "TextFiles", "TW16TextFiles"));
            fPath = Path.Combine(baseDir, "TextFiles", "TW16TextFiles", "TW16Task40FileF.txt");
            gPath = Path.Combine(baseDir, "TextFiles", "TW16TextFiles", "TW16Task40FileG.txt");
            hPath = Path.Combine(baseDir, "TextFiles", "TW16TextFiles", "TW16Task40FileH.txt");
        }

        public string ProcessFile()
        {
            try
            {
                var random = new Random();
                var matrices = Enumerable.Range(0, 5).Select(_ => GenerateMatrix(3, 3, random)).ToList();
                var symmetric = matrices.Where(IsSymmetric).ToList();
                var nonSymmetric = matrices.Where(m => !IsSymmetric(m)).ToList();

                File.WriteAllText(fPath, string.Join("\n\n", matrices.Select(MatrixToString)));
                File.WriteAllText(gPath, string.Join("\n\n", symmetric.Select(MatrixToString)));
                File.WriteAllText(hPath, string.Join("\n\n", nonSymmetric.Select(MatrixToString)));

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

        private bool IsSymmetric(int[][] matrix)
        {
            return Enumerable.Range(0, matrix.Length).All(i =>
                Enumerable.Range(0, matrix[i].Length).All(j =>
                    matrix[i][j] == matrix[j][i]));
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