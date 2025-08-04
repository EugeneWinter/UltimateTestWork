using System.Diagnostics;
using System.IO;

namespace TerminalSolution.Classes.TW16Classes
{
    public class TW16Calculator42
    {
        private readonly string Path1;
        private readonly string Path2;
        private readonly string Path3;
        public TW16Calculator42()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            Directory.CreateDirectory(Path.Combine(baseDir, "TextFiles", "TW16TextFiles"));

            Path1 = Path.Combine(baseDir, "TextFiles", "TW16TextFiles", "TW16Task42File1.txt");
            Path2 = Path.Combine(baseDir, "TextFiles", "TW16TextFiles", "TW16Task42File2.txt");
            Path3 = Path.Combine(baseDir, "TextFiles", "TW16TextFiles", "TW16Task42File3.txt");
        }
        public string ProcessFile()
        {
            try
            {
                var random = new Random();
                List<int[][]> matrices1 = Enumerable.Range(0, 3).Select(_ => GenerateMatrix(3, 3, random)).ToList();
                List<int[][]> matrices2 = Enumerable.Range(0, 4).Select(_ => GenerateMatrix(3, 4, random)).ToList();
                SwapMatrices(matrices1, matrices2);
                WriteLast(matrices1, matrices2);
                File.WriteAllText(Path1, string.Join("\n\n", matrices1.Select(MatrixToString)));
                File.WriteAllText(Path2, string.Join("\n\n", matrices2.Select(MatrixToString)));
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
        private void SwapMatrices(List<int[][]> matrices1, List<int[][]> matrices2)
        {
            int minCount = Math.Min(matrices1.Count, matrices2.Count);
            for (int i = 0; i < minCount; i++)
            {
                if(i % 2 == 0)
                {
                    (matrices1[i], matrices2[i + 1]) = (matrices2[i + 1], matrices1[i]);
                }
            }
        }
        private void WriteLast(List<int[][]> matrices1, List<int[][]> matrices2)
        {
            int minCount = Math.Min(matrices1.Count, matrices2.Count);
            List<List<int[][]>> lists = new(){matrices1, matrices2};
            var largestList = lists.OrderByDescending(list => list.Count).First();
            for (int i = 0; i < largestList.Count; i++)
            {
                File.WriteAllText(Path3, MatrixToString(largestList[i]));
            }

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