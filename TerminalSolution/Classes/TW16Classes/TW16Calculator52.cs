using System.Diagnostics;
using System.IO;

namespace TerminalSolution.Classes.TW16Classes
{
    public class TW16Calculator52
    {
        private readonly string Path1;
        private readonly string Path2;
        private readonly string Path3;
        public TW16Calculator52()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            Directory.CreateDirectory(Path.Combine(baseDir, "TextFiles", "TW16TextFiles"));

            Path1 = Path.Combine(baseDir, "TextFiles", "TW16TextFiles", "TW16Task52File1.txt");
            Path2 = Path.Combine(baseDir, "TextFiles", "TW16TextFiles", "TW16Task52File2.txt");
            Path3 = Path.Combine(baseDir, "TextFiles", "TW16TextFiles", "TW16Task52File3.txt");
        }
        public string ProcessFile()
        {
            try
            {
                var random = new Random();
                List<int[][]> matrices1 = Enumerable.Range(0, 4).Select(_ => GenerateMatrix(2, 2, random)).ToList();
                File.WriteAllText(Path1, string.Join("\n\n", matrices1.Select(MatrixToString)));
                File.WriteAllText(Path2, string.Join("\n\n", matrices1.Select(s => MatrixToString(Tronspoce(s)))));
                File.WriteAllText(Path3, string.Join("\n\n", matrices1.Select(MatrixToString)));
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
        private int[][] Tronspoce(int[][] matrice)
        {
            for (int i = 0; i < matrice.Length; i++)
            {
                for (int j = 0; j < matrice[i].Length; j++)
                {
                    matrice[i][j] = matrice[j][i];
                }
            }
            return matrice;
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