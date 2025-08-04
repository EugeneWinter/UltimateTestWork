using System;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace TerminalSolution.Classes.TW16Classes
{
    public class TW16Calculator32
    {
        private readonly string fPath;
        private readonly string gPath;
        private readonly string hPath;

        public TW16Calculator32()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            Directory.CreateDirectory(Path.Combine(baseDir, "TextFiles", "TW16TextFiles"));

            fPath = Path.Combine(baseDir, "TextFiles", "TW16TextFiles", "TW16Task32FileF.txt");
            gPath = Path.Combine(baseDir, "TextFiles", "TW16TextFiles", "TW16Task32FileG.txt");
            hPath = Path.Combine(baseDir, "TextFiles", "TW16TextFiles", "TW16Task32FileH.txt");
        }

        public string ProcessFiles()
        {
            try
            {
                var random = new Random();
                var matricesF = Enumerable.Range(0, 5)
                    .Select(_ => GenerateMatrix(3, 3, random)).ToList();

                var matricesG = Enumerable.Range(0, 3)
                    .Select(_ => GenerateMatrix(3, 3, random)).ToList();

                var (source, target) = matricesF.Count > matricesG.Count
                    ? (matricesF, matricesG) : (matricesG, matricesF);

                var extra = source.Skip(target.Count).ToList();
                source = source.Take(target.Count).ToList();

                File.WriteAllText(fPath, string.Join("\n\n", matricesF.Select(MatrixToString)));
                File.WriteAllText(gPath, string.Join("\n\n", matricesG.Select(MatrixToString)));
                File.WriteAllText(hPath, string.Join("\n\n", extra.Select(MatrixToString)));

                OpenFile(fPath);
                OpenFile(gPath);
                OpenFile(hPath);

                return $"Файлы созданы:\nF: {fPath}\nG: {gPath}\nH: {hPath}";
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка: {ex.Message}");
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