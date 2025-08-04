using System;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace TerminalSolution.Classes.TW16Classes
{
    public class TW16Calculator33
    {
        private readonly string fPath;
        private readonly string gPath;

        public TW16Calculator33()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            Directory.CreateDirectory(Path.Combine(baseDir, "TextFiles", "TW16TextFiles"));

            fPath = Path.Combine(baseDir, "TextFiles", "TW16TextFiles", "TW16Task33FileF.txt");
            gPath = Path.Combine(baseDir, "TextFiles", "TW16TextFiles", "TW16Task33FileG.txt");
        }

        public string ProcessFiles()
        {
            try
            {
                var random = new Random();
                var structures = Enumerable.Range(0, 3)
                    .Select(_ => new {
                        Matrix1 = GenerateMatrix(2, 3, random),
                        Matrix2 = GenerateMatrix(3, 2, random)
                    }).ToList();

                File.WriteAllText(fPath, string.Join("\n\n", structures.Select(s =>
                    $"Matrix1:\n{MatrixToString(s.Matrix1)}\n\nMatrix2:\n{MatrixToString(s.Matrix2)}")));

                var products = structures.Select(s => MultiplyMatrices(s.Matrix1, s.Matrix2)).ToList();
                File.WriteAllText(gPath, string.Join("\n\n", products.Select(MatrixToString)));

                OpenFile(fPath);
                OpenFile(gPath);

                return $"Файлы созданы:\nF: {fPath}\nG: {gPath}";
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка: {ex.Message}");
            }
        }

        private int[][] MultiplyMatrices(int[][] a, int[][] b)
        {
            int rows = a.Length;
            int cols = b[0].Length;
            int[][] result = new int[rows][];

            for (int i = 0; i < rows; i++)
            {
                result[i] = new int[cols];
                for (int j = 0; j < cols; j++)
                {
                    result[i][j] = Enumerable.Range(0, a[0].Length)
                        .Sum(k => a[i][k] * b[k][j]);
                }
            }

            return result;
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