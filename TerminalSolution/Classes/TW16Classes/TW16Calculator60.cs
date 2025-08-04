using System.Diagnostics;
using System.IO;

namespace TerminalSolution.Classes.TW16Classes
{
    public class TW16Calculator60
    {
        private readonly string Path1;
        private readonly string Path2;
        public TW16Calculator60()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            Directory.CreateDirectory(Path.Combine(baseDir, "TextFiles", "TW16TextFiles"));

            Path1 = Path.Combine(baseDir, "TextFiles", "TW16TextFiles", "TW16Task60File1.txt");
            Path2 = Path.Combine(baseDir, "TextFiles", "TW16TextFiles", "TW16Task60File2.txt");
        }
        public string ProcessFile()
        {
            try
            {
                var random = new Random();
                List<int[][]> matrices1 = Enumerable.Range(0, 3).Select(_ => GenerateMatrix(3, 3, random)).ToList();
                List<int[][]> matrices2 = Enumerable.Range(0, 3).Select(_ => GenerateMatrix(3, 3, random)).ToList();
                for (int i = 0; i < matrices1.Count; i++)
                {
                    SwapMainDiagonals(matrices1[i], matrices2[i]);
                }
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
        private void SwapMainDiagonals(int[][] matrix1, int[][] matrix2)
        {
            for (int i = 0; i < matrix1.Length; i++)
            {
                (matrix2[i][i], matrix1[i][i]) = (matrix1[i][i], matrix2[i][i]);
            }
        }
        private int[][] GenerateMatrix(int rows, int cols, Random random)
        {
            return Enumerable.Range(0, rows)
                .Select(_ => Enumerable.Range(0, cols)
                    .Select(__ => random.Next(1, 3)).ToArray())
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