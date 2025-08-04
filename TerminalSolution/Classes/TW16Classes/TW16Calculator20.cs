using System;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace TerminalSolution.Classes.TW16Classes
{
    public class TW16Calculator20
    {
        private readonly string _sourceFilePath;
        private readonly string _destFilePath;

        public TW16Calculator20()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string textFilesDir = Path.Combine(baseDir, "TextFiles", "TW16TextFiles");
            Directory.CreateDirectory(textFilesDir);
            _sourceFilePath = Path.Combine(textFilesDir, "TW16Task20FileF.txt");
            _destFilePath = Path.Combine(textFilesDir, "TW16Task20FileG.txt");
        }

        public string ReverseFileContent()
        {
            try
            {
                var random = new Random();
                string content = new string(
                    Enumerable.Range(0, 15)
                    .Select(_ => (char)random.Next('A', 'Z' + 1))
                    .ToArray());

                File.WriteAllText(_sourceFilePath, content);

                char[] charArray = content.ToCharArray();
                Array.Reverse(charArray);
                string reversedContent = new string(charArray);

                File.WriteAllText(_destFilePath, reversedContent);

                OpenFile(_sourceFilePath);
                OpenFile(_destFilePath);

                return $"Исходный файл: {content}\n" +
                       $"Обратный порядок: {reversedContent}";
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка в задании 20: {ex.Message}");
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