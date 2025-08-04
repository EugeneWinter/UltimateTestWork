using System;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace TerminalSolution.Classes.TW16Classes
{
    public class TW16Calculator38
    {
        private readonly string fPath;
        private readonly string gPath;

        public TW16Calculator38()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            Directory.CreateDirectory(Path.Combine(baseDir, "TextFiles", "TW16TextFiles"));
            fPath = Path.Combine(baseDir, "TextFiles", "TW16TextFiles", "TW16Task38FileF.txt");
            gPath = Path.Combine(baseDir, "TextFiles", "TW16TextFiles", "TW16Task38FileG.txt");
        }

        public string ProcessFiles()
        {
            try
            {
                var random = new Random();
                var matricesF = Enumerable.Range(0, 5).Select(_ => GenerateMatrix(3, 3, random)).ToList();
                var matricesG = Enumerable.Range(0, 3).Select(_ => GenerateMatrix(3, 3, random)).ToList();

                if (matricesF.Count > matricesG.Count)
                {
                    matricesG.AddRange(Enumerable.Repeat(GenerateIdentityMatrix(3), matricesF.Count - matricesG.Count));
                }
                else if (matricesG.Count > matricesF.Count)
                {
                    matricesF.AddRange(Enumerable.Repeat(GenerateIdentityMatrix(3), matricesG.Count - matricesF.Count));
                }

                File.WriteAllText(fPath, string.Join("\n\n", matricesF.Select(MatrixToString)));
                File.WriteAllText(gPath, string.Join("\n\n", matricesG.Select(MatrixToString)));

                OpenFile(fPath);
                OpenFile(gPath);

                return $"Файлы созданы:\nF: {fPath}\nG: {gPath}";
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка: {ex.Message}");
            }
        }

        private int[][] GenerateIdentityMatrix(int size)
        {
            return Enumerable.Range(0, size).Select(i => Enumerable.Range(0, size).Select(j => i == j ? 1 : 0).ToArray()).ToArray();
        }

        private int[][] GenerateMatrix(int rows, int cols, Random random)
        {
            return Enumerable.Range(0, rows).Select(_ => Enumerable.Range(0, cols).Select(__ => random.Next(0, 10)).ToArray()).ToArray();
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
                    Process.Start(new ProcessStartInfo { FileName = path, UseShellExecute = true });
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Не удалось открыть файл: {ex.Message}");
            }
        }
    }
}