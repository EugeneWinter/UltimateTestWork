using System.Diagnostics;
using System.IO;

namespace TerminalSolution.Classes.TW16Classes
{
    public class TW16Calculator46
    {
        private readonly string Path1;
        private readonly string Path2;
        public TW16Calculator46()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            Directory.CreateDirectory(Path.Combine(baseDir, "TextFiles", "TW16TextFiles"));

            Path1 = Path.Combine(baseDir, "TextFiles", "TW16TextFiles", "TW16Task46File1.txt");
            Path2 = Path.Combine(baseDir, "TextFiles", "TW16TextFiles", "TW16Task46File2.txt");
        }
        public string ProcessFile()
        {
            try
            {
                var random = new Random();
                List<int[][]> matrices1 = Enumerable.Range(0, 3).Select(_ => GenerateMatrix(2, 2, random)).ToList();
                List<int[][]> matrices2 = Enumerable.Range(0, 4).Select(_ => GenerateMatrix(2, 2, random)).ToList();
                matrices2.AddRange(MatrixOpredelitels(matrices1));
                matrices2.AddRange(MatrixOpredelitels(matrices2));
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
        private List<int[][]> MatrixOpredelitels(List<int[][]> matrices)
        {
            List<int[][]> resultMatrices = [];
            for(int m = 0; m < matrices.Count; m++)
            {
                if (matrices[m][0][0] * matrices[m][1][1] - matrices[m][0][1] * matrices[m][1][0] == 5)
                {
                    resultMatrices.Add(matrices[m]);
                }
            }
            return resultMatrices;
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