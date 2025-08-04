using System.Diagnostics;
using System.IO;

namespace TerminalSolution.Classes.TW16Classes
{
    public class TW16Calculator50
    {
        private readonly string Path1;
        private readonly string Path2;
        public TW16Calculator50()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            Directory.CreateDirectory(Path.Combine(baseDir, "TextFiles", "TW16TextFiles"));

            Path1 = Path.Combine(baseDir, "TextFiles", "TW16TextFiles", "TW16Task50File1.txt");
            Path2 = Path.Combine(baseDir, "TextFiles", "TW16TextFiles", "TW16Task50File2.txt");
        }
        public string ProcessFile()
        {
            try
            {
                var random = new Random();
                List<int[][]> matrices1 = Enumerable.Range(0, 4).Select(_ => GenerateMatrix(2, 2, random)).ToList();
                List<int[][]> matrices2 = Enumerable.Range(0, 5).Select(_ => GenerateMatrix(2, 2, random)).ToList();
                AddMatrices(matrices1, matrices2);
                File.WriteAllText(Path1, string.Join("\n\n", matrices1.Select(MatrixToString)));
                File.WriteAllText(Path2, string.Join("\n\n", matrices2.Select(MatrixToString)));
                OpenFile(Path1);
                OpenFile(Path2);

                return $"Файлы созданы:\n1: {Path1}\n2: {Path2}";
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка: {ex.Message}");
            }
        }
        private void AddMatrices(List<int[][]> matrices1, List<int[][]> matrices2)
        {
            int[][] matrix = matrices1[0];
            for(int i = 0; i < matrix.Length; i++)
            {
                for(int j = 0; j < matrix[i].Length; j++)
                {
                    matrix[i][j] = 1;
                }
            }
            if(matrices1.Count < matrices2.Count)
            {
                for(int i = 0; i < (matrices2.Count - matrices1.Count); i++)
                {
                    matrices1.Insert(0, matrix);
                }
            }
            else
            {
                for (int i = 0; i < (matrices1.Count - matrices2.Count); i++)
                {
                    matrices2.Insert(0, matrix);
                }
            }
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