using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;

namespace TerminalSolution.Classes.TW16Classes
{
    public class TW16Calculator10
    {
        private readonly string _fileFPath;
        private readonly string _fileGPath;
        private readonly string _fileHPath;

        public TW16Calculator10()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string textFilesDir = Path.Combine(baseDir, "TextFiles", "TW16TextFiles");
            Directory.CreateDirectory(textFilesDir);
            _fileFPath = Path.Combine(textFilesDir, "TW16Task10FileF.txt");
            _fileGPath = Path.Combine(textFilesDir, "TW16Task10FileG.txt");
            _fileHPath = Path.Combine(textFilesDir, "TW16Task10FileH.txt");
        }

        public string InterleaveFiles()
        {
            try
            {
                var random = new Random();
                string contentF = new string(
                    Enumerable.Range(0, 10)
                    .Select(_ => (char)random.Next('A', 'Z' + 1))
                    .ToArray());

                string contentG = new string(
                    Enumerable.Range(0, 10)
                    .Select(_ => (char)random.Next('a', 'z' + 1))
                    .ToArray());

                File.WriteAllText(_fileFPath, contentF);
                File.WriteAllText(_fileGPath, contentG);

                var interleaved = new StringBuilder();
                int maxLength = Math.Max(contentF.Length, contentG.Length);

                for (int i = 0; i < maxLength; i++)
                {
                    if (i < contentF.Length) interleaved.Append(contentF[i]);
                    if (i < contentG.Length) interleaved.Append(contentG[i]);
                }

                File.WriteAllText(_fileHPath, interleaved.ToString());

                OpenFile(_fileFPath);
                OpenFile(_fileGPath);
                OpenFile(_fileHPath);

                return $"Файл F: {contentF}\n" +
                       $"Файл G: {contentG}\n" +
                       $"Переплетённый результат в H: {interleaved}";
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка в задании 10: {ex.Message}");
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