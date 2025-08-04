using System.Diagnostics;
using System.IO;

namespace TerminalSolution.Classes.TW16Classes
{
    public class TW16Calculator51
    {
        private readonly string Path1;
        private readonly string Path2;
        public TW16Calculator51()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            Directory.CreateDirectory(Path.Combine(baseDir, "TextFiles", "TW16TextFiles"));

            Path1 = Path.Combine(baseDir, "TextFiles", "TW16TextFiles", "TW16Task51File1.txt");
            Path2 = Path.Combine(baseDir, "TextFiles", "TW16TextFiles", "TW16Task51File2.txt");
        }
        public string ProcessFile()
        {
            try
            {
                var random = new Random();
                List<int[][]> matrices = Enumerable.Range(0, 4).Select(_ => GenerateMatrix(3, 3, random)).ToList();
                File.WriteAllText(Path1, string.Join("\n\n", matrices.Select(s => $"{MatrixToString(s)}\nРазность матрицы:{FindRaznost(s)}\n")));
                List<int[][]> matrices2 = SwapMatrices(matrices);
                File.WriteAllText(Path2, string.Join("\n\n", matrices2.Select(s => $"{MatrixToString(s)}\nРазность матрицы:{FindRaznost(s)}\n")));
                OpenFile(Path1);
                OpenFile(Path2);

                return $"Файлы созданы:\n1: {Path1}\n2: {Path2}";
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка: {ex.Message}");
            }
        }
        private List<int[][]> SwapMatrices(List<int[][]> matrices1)
        {
            List<int[][]> matrices2 = [];
            for(int m = 0; m < matrices1.Count; m++)
            {
                if (FindRaznost(matrices1[m]) % 2 == 0)
                {
                    matrices2.Add(Tronspoce(matrices1[m]));
                }
            }
            return matrices2;
        }
        private int[][] Tronspoce(int[][] matrice)
        {
            for(int i = 0; i < matrice.Length; i++)
            {
                for(int j = 0; j < matrice[i].Length; j++)
                {
                    matrice[i][j] = matrice[j][i];
                }
            }
            return matrice;
        }
        private int FindRaznost(int[][] matrices)
        {
            int raznost = matrices[0][0];
            for(int i = 0; i < matrices.Length; i++)
            {
                for(int j = 0; j < matrices[i].Length; j++)
                {
                    raznost -= matrices[i][j];
                }
            }
            return raznost;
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