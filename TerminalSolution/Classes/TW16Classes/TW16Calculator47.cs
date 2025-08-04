using System.Diagnostics;
using System.IO;

namespace TerminalSolution.Classes.TW16Classes
{
    public class TW16Calculator47
    {
        private readonly string Path1;
        private readonly string Path2;
        public TW16Calculator47()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            Directory.CreateDirectory(Path.Combine(baseDir, "TextFiles", "TW16TextFiles"));

            Path1 = Path.Combine(baseDir, "TextFiles", "TW16TextFiles", "TW16Task47File1.txt");
            Path2 = Path.Combine(baseDir, "TextFiles", "TW16TextFiles", "TW16Task47File2.txt");
        }
        public string ProcessFile()
        {
            try
            {
                var random = new Random();
                List<int[][]> matrices = Enumerable.Range(0, 3).Select(_ => GenerateMatrix(3, 4, random)).ToList();
                List<int[]> vectors = Enumerable.Range(0, 3).Select(_ => GenerateVector(3, random)).ToList();
                File.WriteAllText(Path1, string.Join("\n\n", matrices.Select(MatrixToString)));
                File.WriteAllText(Path2, string.Join("\n\n", vectors.Select(s => string.Join(", ", s))));
                List<int> results = [];
                for (int i = 0; i < matrices.Count; i++)
                {
                    int product = CalculateMatrixVectorProduct(matrices[i], vectors[i]);
                    results.Add(product);
                    Console.WriteLine($"Результат для пары {i + 1}: {product}");
                }
                File.AppendAllText(Path2, string.Join("\n\n", results.Select(s => string.Join(",", s))));
                OpenFile(Path1);
                OpenFile(Path2);

                return $"Файлы созданы:\n1: {Path1}\n2: {Path2}";
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка: {ex.Message}");
            }
        }

        private int CalculateMatrixVectorProduct(int[][] matrix, int[] vector)
        {
            int rows = matrix.Length;
            int result = 0;
            for (int i = 0; i < rows; i++)
            {
                int cols = matrix[i].Length - 1;
                int rowProduct = 0;
                for (int j = 0; j < cols; j++)
                {
                    rowProduct += matrix[i][j] * vector[j];
                }
                rowProduct += matrix[i][cols];
                result += rowProduct;
            }
            return result;
        }
        private int[] GenerateVector(int length, Random random)
        {
            return Enumerable.Range(0, length)
                .Select(_ => random.Next(0, 5))
                .ToArray();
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