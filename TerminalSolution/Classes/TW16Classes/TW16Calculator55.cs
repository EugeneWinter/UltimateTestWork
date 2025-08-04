using System.Diagnostics;
using System.IO;

namespace TerminalSolution.Classes.TW16Classes
{
    public class TW16Calculator55
    {
        private readonly string Path1;
        private readonly string Path2;
        public TW16Calculator55()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            Directory.CreateDirectory(Path.Combine(baseDir, "TextFiles", "TW16TextFiles"));

            Path1 = Path.Combine(baseDir, "TextFiles", "TW16TextFiles", "TW16Task55File1.txt");
            Path2 = Path.Combine(baseDir, "TextFiles", "TW16TextFiles", "TW16Task55File2.txt");
        }
        public string ProcessFile()
        {
            try
            {
                var random = new Random();
                List<int[][]> matrices1 = Enumerable.Range(0, 3).Select(_ => GenerateMatrix(3, 3, random)).ToList();
                List<int[][]> matrices2 = Enumerable.Range(0, 4).Select(_ => GenerateMatrix(3, 3, random)).ToList();
                WriteLast(matrices1, matrices2);
                File.WriteAllText(Path1, string.Join("\n\n", matrices1.Select(MatrixToString)));
                File.WriteAllText(Path2, string.Join("\n\n", matrices2.Select(MatrixToString)));
                OpenFile(Path1);
                OpenFile(Path2);

                return $"Файлы созданы:\n1: {Path1}\n2: {Path2}\n";
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка: {ex.Message}");
            }
        }
        private void WriteLast(List<int[][]> matrices1, List<int[][]> matrices2)
        {
            List<int[][]> matricesToMove = new List<int[][]>();

            for (int m = 0; m < matrices1.Count; m++)
            {
                int sum = 0;
                // Считаем сумму элементов первой строки матрицы
                for (int i = 0; i < matrices1[m][0].Length; i++)
                {
                    sum += matrices1[m][0][i];
                }

                if (sum > 5)
                {
                    matricesToMove.Add(matrices1[m]);
                }
            }
            matrices2.AddRange(matricesToMove);

            foreach (var matrix in matricesToMove)
            {
                matrices1.Remove(matrix);
            }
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