using System.Diagnostics;
using System.IO;

namespace TerminalSolution.Classes.TW16Classes
{
    public class TW16Calculator21
    {
        private readonly string filePath;
        private const int DatesCount = 5;

        public TW16Calculator21()
        {
            //указываем путь
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            filePath = Path.Combine(baseDir, "TextFiles", "TW16TextFiles", "TW16Task21File.txt");

            //если путь не совпадает, создаётся файл, хз, то что выше работает через очко, попробуйте разобраться
            Directory.CreateDirectory(Path.GetDirectoryName(filePath));
        }

        public string ProcessDates()
        {
            try
            {
                var dates = GenerateRandomDates(DatesCount); //само задание
                var dateStrings = dates.Select(d => d.ToString("dd.MM.yyyy")).ToList();
                DateTime latestDate = dates.Max();
                dateStrings.Add($"\nСамая поздняя дата: {latestDate:dd.MM.yyyy}");

                //записываем в файл, старые данные стираются
                File.WriteAllLines(filePath, dateStrings);

                //файл открывается в текстовом редакторе
                OpenFileInDefaultEditor();

                //ответ
                return $"Файл с датами успешно создан:\n{filePath}\n\n" +
                       $"Самая поздняя дата: {latestDate:dd.MM.yyyy}";
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при обработке дат: {ex.Message}");
            }
        }

        private List<DateTime> GenerateRandomDates(int count)
        {
            var random = new Random();
            var startDate = new DateTime(2000, 1, 1);
            int range = (DateTime.Today - startDate).Days;

            return Enumerable.Range(0, count)
                .Select(_ => startDate.AddDays(random.Next(range)))
                .ToList();
        }

        private void OpenFileInDefaultEditor()
        {
            try
            {
                if (!File.Exists(filePath))
                {
                    throw new FileNotFoundException("Файл с датами не был создан");
                }

                Process.Start(new ProcessStartInfo
                {
                    FileName = filePath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                throw new Exception($"Не удалось открыть файл: {ex.Message}");
            }
        }
    }
}