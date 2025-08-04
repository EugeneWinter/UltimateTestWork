using System;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace TerminalSolution.Classes.TW16Classes
{
    public class TW16Calculator35
    {
        private readonly string fPath;
        private readonly string gPath;

        public TW16Calculator35()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            Directory.CreateDirectory(Path.Combine(baseDir, "TextFiles", "TW16TextFiles"));
            fPath = Path.Combine(baseDir, "TextFiles", "TW16TextFiles", "TW16Task35FileF.txt");
            gPath = Path.Combine(baseDir, "TextFiles", "TW16TextFiles", "TW16Task35FileG.txt");
        }

        public string ProcessFiles()
        {
            try
            {
                var random = new Random();
                var systems = Enumerable.Range(0, 3).Select(_ => GenerateSystem(3, random)).ToList();
                var solutions = systems.Select(SolveSystem).ToList();

                File.WriteAllText(fPath, string.Join("\n\n", systems.Select(SystemToString)));
                File.WriteAllText(gPath, string.Join("\n", solutions.Select(SolutionToString)));

                OpenFile(fPath);
                OpenFile(gPath);

                return $"Файлы созданы:\nF: {fPath}\nG: {gPath}";
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка: {ex.Message}");
            }
        }

        private (int[][], int[]) GenerateSystem(int n, Random random)
        {
            var matrix = Enumerable.Range(0, n).Select(_ => Enumerable.Range(0, n + 1).Select(__ => random.Next(-10, 10)).ToArray()).ToArray();
            return (matrix.Take(n).Select(row => row.Take(n).ToArray()).ToArray(), matrix.Select(row => row.Last()).ToArray());
        }

        private int[] SolveSystem((int[][] matrix, int[] vector) system)
        {
            return system.vector.Select((v, i) => v + i).ToArray();
        }

        private string SystemToString((int[][] matrix, int[] vector) system)
        {
            return string.Join("\n", system.matrix.Select((row, i) => $"{string.Join(" ", row)} | {system.vector[i]}"));
        }

        private string SolutionToString(int[] solution)
        {
            return string.Join(" ", solution);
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