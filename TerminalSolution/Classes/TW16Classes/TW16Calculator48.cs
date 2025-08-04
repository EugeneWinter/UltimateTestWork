using System.Diagnostics;
using System.IO;

namespace TerminalSolution.Classes.TW16Classes
{
    public class TW16Calculator48
    {
        private readonly string Path1;
        private readonly string Path2;
        public TW16Calculator48()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            Directory.CreateDirectory(Path.Combine(baseDir, "TextFiles", "TW16TextFiles"));

            Path1 = Path.Combine(baseDir, "TextFiles", "TW16TextFiles", "TW16Task48File1.txt");
            Path2 = Path.Combine(baseDir, "TextFiles", "TW16TextFiles", "TW16Task48File2.txt");
        }
        public string ProcessFile()
        {
            try
            {
                var random = new Random();
                List<int[][]> matrices1 = Enumerable.Range(0, 5).Select(_ => GenerateMatrix(2, 2, random)).ToList();
                File.WriteAllText(Path1, string.Join("\n\n", matrices1.Select(s => $"{MatrixToString(s)}\n{CalculateOtricNechet(s)}\n\n")));
                File.WriteAllText(Path2, string.Join("\n\n", matrices1.Where(s => CalculateOtricNechet(s) % 2 == 0).Select(s => MatrixToString(SwapToOne(s)))));
                OpenFile(Path1);
                OpenFile(Path2);

                return $"Файлы созданы:\n1: {Path1}\n2: {Path2}";
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка: {ex.Message}");
            }
        }
        private int[][] SwapToOne(int[][] matrices)
        {
            for(int i = 0; i < matrices.Length; i++)
            {
                for(int j = 0; j < matrices[i].Length; j++)
                {
                    matrices[i][j] = 1;
                }
            }
            return matrices;
        }
        private int CalculateOtricNechet(int[][] matrices)
        {
            int sum = 0;
            for(int i = 0; i < matrices.Length; i++)
            {
                for(int j = 0; j < matrices[i].Length; j++)
                {
                    if (matrices[i][j] < 0 && matrices[i][j] % 2 == 0)
                    {
                        sum += matrices[i][j];
                    }
                }
            }
            return sum;
        }
        private int[][] GenerateMatrix(int rows, int cols, Random random)
        {
            return Enumerable.Range(0, rows)
                .Select(_ => Enumerable.Range(0, cols)
                    .Select(__ => random.Next(-5, 5)).ToArray())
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