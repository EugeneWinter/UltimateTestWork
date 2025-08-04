using System;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace TerminalSolution.Classes.TW16Classes
{
    public class TW16Calculator9
    {
        private readonly string _sourceFilePath;
        private readonly string _destFilePath;

        public TW16Calculator9()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string textFilesDir = Path.Combine(baseDir, "TextFiles", "TW16TextFiles");
            Directory.CreateDirectory(textFilesDir);
            _sourceFilePath = Path.Combine(textFilesDir, "TW16Task9FileF.txt");
            _destFilePath = Path.Combine(textFilesDir, "TW16Task9FileG.txt");
        }

        public string CopyFile()
        {
            try
            {
                var random = new Random();
                string content = new string(
                    Enumerable.Range(0, 20)
                    .Select(_ => (char)random.Next('A', 'Z' + 1))
                    .ToArray());

                File.WriteAllText(_sourceFilePath, content);
                File.Copy(_sourceFilePath, _destFilePath, true);

                OpenFile(_sourceFilePath);
                OpenFile(_destFilePath);

                return $"Исходный файл создан: {_sourceFilePath}\n" +
                       $"Копия создана: {_destFilePath}\n" +
                       $"Содержимое: {content}";
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка в задании 9: {ex.Message}");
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