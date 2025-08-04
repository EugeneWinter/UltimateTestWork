using System.Diagnostics;
using System.IO;

namespace TerminalSolution.Classes.TW16Classes
{
    public class TW16Calculator57
    {
        private readonly string Path1;
        private readonly string Path2;
        public TW16Calculator57()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            Directory.CreateDirectory(Path.Combine(baseDir, "TextFiles", "TW16TextFiles"));

            Path1 = Path.Combine(baseDir, "TextFiles", "TW16TextFiles", "TW16Task57File1.txt");
            Path2 = Path.Combine(baseDir, "TextFiles", "TW16TextFiles", "TW16Task57File2.txt");
        }
        public string ProcessFile()
        {
            try
            {
                var random = new Random();
                var structures = Enumerable.Range(0, 6)
                .Select(_ => new {
                    Matrix1 = GenerateMatrix(2, 2, random),
                    Matrix2 = GenerateMatrix(2, 3, random)
                }).ToList();
                File.WriteAllText(Path1, string.Join("\n\n", structures.Select(s =>
                    $"Matrix1:\n{MatrixToString(s.Matrix1)}\n\nMatrix2:\n{MatrixToString(s.Matrix2)}")));
                File.WriteAllText(Path2, string.Join("\n\n", structures.Where(s => FindFirstCol(s.Matrix1) == 6).Select(s => MatrixToString(s.Matrix1))));
                File.AppendAllText(Path2, string.Join("\n\n", structures.Where(s => FindFirstCol(s.Matrix2) == 6).Select(s => MatrixToString(s.Matrix2))));
                OpenFile(Path1);
                OpenFile(Path2);

                return $"Файлы созданы:\n1: {Path1}\n2: {Path2}\n";
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка: {ex.Message}");
            }
        }
        private int FindFirstCol(int[][] matrix)
        {
            return matrix.Sum(row => row[0]);
        }
        private int[][] GenerateMatrix(int rows, int cols, Random random)
        {
            return Enumerable.Range(0, rows)
                .Select(_ => Enumerable.Range(0, cols)
                    .Select(__ => random.Next(0, 5)).ToArray())
                .ToArray();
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