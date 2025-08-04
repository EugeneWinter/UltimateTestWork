using System.Diagnostics;
using System.IO;

namespace TerminalSolution.Classes.TW16Classes
{
    public class TW16Calculator41
    {
        private readonly string Path1;
        private readonly string Path2;
        private readonly string Path3;

        public TW16Calculator41()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            Directory.CreateDirectory(Path.Combine(baseDir, "TextFiles", "TW16TextFiles"));

            Path1 = Path.Combine(baseDir, "TextFiles", "TW16TextFiles", "TW16Task41File1.txt");
            Path2 = Path.Combine(baseDir, "TextFiles", "TW16TextFiles", "TW16Task41File2.txt");
            Path3 = Path.Combine(baseDir, "TextFiles", "TW16TextFiles", "TW16Task41File3.txt");
        }

        public string ProcessFile()
        {
            try
            {
                var random = new Random();
                List<int[][]> matrices1 = Enumerable.Range(0, 3).Select(_ => GenerateMatrix(3, 3, random)).ToList();
                List<int[][]> matrices2 = Enumerable.Range(0, 3).Select(_ => GenerateMatrix(3, 4, random)).ToList();
                var result = new List<(int[][], int[][], int[][])>();
                File.WriteAllText(Path1, string.Join("\n\n", matrices1.Select(MatrixToString)));
                File.WriteAllText(Path2, string.Join("\n\n", matrices2.Select(MatrixToString)));
                for (int i = 0; i < matrices1.Count; i++)
                {
                    File.WriteAllText(Path3, $"Компонента {i + 1}:\n");
                    File.WriteAllText(Path3, "Матрица A (3×3):\n" + MatrixToString(matrices1[i]) + "\n\n");
                    File.WriteAllText(Path3, "Матрица B (3×4):\n" + MatrixToString(matrices2[i]) + "\n\n");
                    File.WriteAllText(Path3, "Результат умножения (3×4):\n" + MatrixToString(MultiplyMatrices(matrices1[i], matrices2[i])) + "\n\n");

                }

                OpenFile(Path1);
                OpenFile(Path2);
                OpenFile(Path3);

                return $"Файлы созданы:\n1: {Path1}\n2: {Path2}\n3: {Path3}";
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
                    .Select(__ => random.Next(0, 10)).ToArray())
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