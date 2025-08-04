using System;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace TerminalSolution.Classes.TW16Classes
{
    public class TW16Calculator12
    {
        private readonly string _filePath;

        public TW16Calculator12()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string textFilesDir = Path.Combine(baseDir, "TextFiles", "TW16TextFiles");
            Directory.CreateDirectory(textFilesDir);
            _filePath = Path.Combine(textFilesDir, "TW16Task12FileF.txt");
        }

        public string CheckFirstTwoChars()
        {
            try
            {
                var random = new Random();
                string content;

                if (random.Next(2) == 0)
                {
                    content = $"{random.Next(10)}{random.Next(10)}" +
                             new string(Enumerable.Range(0, 8)
                                .Select(_ => (char)random.Next('A', 'Z' + 1))
                                .ToArray());
                }
                else
                {
                    content = new string(Enumerable.Range(0, 10)
                        .Select(_ => (char)random.Next('A', 'Z' + 1))
                        .ToArray());
                }

                File.WriteAllText(_filePath, content);

                bool areDigits = content.Length >= 2 &&
                               char.IsDigit(content[0]) &&
                               char.IsDigit(content[1]);

                string result;
                if (areDigits)
                {
                    int number = int.Parse(content.Substring(0, 2));
                    bool isEven = number % 2 == 0;
                    result = $"Первые два символа: цифры {content[0]} и {content[1]}\n" +
                            $"Образованное число: {number}\n" +
                            $"Число {(isEven ? "чётное" : "нечётное")}";
                }
                else
                {
                    result = "Первые два символа не являются цифрами";
                }

                OpenFile(_filePath);

                return $"Файл: {content}\n" + result;
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка в задании 12: {ex.Message}");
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