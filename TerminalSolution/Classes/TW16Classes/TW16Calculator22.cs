using System;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace TerminalSolution.Classes.TW16Classes
{
    public class TW16Calculator22
    {
        private readonly string fPath;
        private readonly string gPath;
        private readonly string hPath;

        public TW16Calculator22()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            Directory.CreateDirectory(Path.Combine(baseDir, "TextFiles", "TW16TextFiles"));

            fPath = Path.Combine(baseDir, "TextFiles", "TW16TextFiles", "TW16Task22FileF.txt");
            gPath = Path.Combine(baseDir, "TextFiles", "TW16TextFiles", "TW16Task22FileG.txt");
            hPath = Path.Combine(baseDir, "TextFiles", "TW16TextFiles", "TW16Task22FileH.txt");
        }

        public string ProcessFiles()
        {
            try
            {
                var random = new Random();

                string fContent = new string(Enumerable.Range(0, 10)
                    .Select(_ => (char)random.Next('A', 'Z' + 1))
                    .ToArray());

                string gContent = new string(Enumerable.Range(0, 10)
                    .Select(_ => (char)random.Next('a', 'z' + 1))
                    .ToArray());

                File.WriteAllText(fPath, fContent);
                File.WriteAllText(gPath, gContent);
                File.WriteAllText(hPath, fContent + gContent);

                OpenFile(fPath);
                OpenFile(gPath);
                OpenFile(hPath);

                return $"Файлы созданы и открыты:\nF: {fPath}\nG: {gPath}\nH: {hPath}";
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка: {ex.Message}");
            }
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