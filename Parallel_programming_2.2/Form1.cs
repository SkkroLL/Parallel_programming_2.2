using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Parallel_programming_2._2
{
    public partial class Form1 : Form
    {
        private List<Resume> resumes = new List<Resume>();

        public Form1()
        {
            InitializeComponent();
            CreateSampleResumes();
        }

        // примеры резюме для тестирования
        private void CreateSampleResumes()
        {
            string folder = "Resumes";
            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            // несколько тестовых резюме
            string[] sampleResumes = {
                "ФИО: Иванов Иван Иванович\nГород: Москва\nОпыт: 5\nЗарплата: 100000",
                "ФИО: Петров Петр Петрович\nГород: Санкт-Петербург\nОпыт: 3\nЗарплата: 80000",
                "ФИО: Сидорова Анна Владимировна\nГород: Москва\nОпыт: 7\nЗарплата: 120000",
                "ФИО: Козлов Дмитрий Сергеевич\nГород: Екатеринбург\nОпыт: 2\nЗарплата: 60000",
                "ФИО: Николаева Ольга Игоревна\nГород: Москва\nОпыт: 1\nЗарплата: 50000",
                "ФИО: Смирнов Алексей Викторович\nГород: Санкт-Петербург\nОпыт: 4\nЗарплата: 90000"
            };

            for (int i = 0; i < sampleResumes.Length; i++)
            {
                File.WriteAllText(Path.Combine(folder, $"resume{i + 1}.txt"), sampleResumes[i]);
            }
        }

        // класс для хранения данных резюме
        public class Resume
        {
            public string Name { get; set; }
            public string City { get; set; }
            public int ExperienceYears { get; set; }
            public decimal SalaryExpectation { get; set; }
            public string FileName { get; set; }
        }

        // парсинг файла резюме
        private Resume ParseResumeFile(string filePath)
        {
            var lines = File.ReadAllLines(filePath);
            var resume = new Resume { FileName = Path.GetFileName(filePath) };

            foreach (var line in lines)
            {
                if (line.StartsWith("ФИО:")) resume.Name = line.Substring(4).Trim();
                else if (line.StartsWith("Город:")) resume.City = line.Substring(6).Trim();
                else if (line.StartsWith("Опыт:")) resume.ExperienceYears = int.Parse(line.Substring(5).Trim());
                else if (line.StartsWith("Зарплата:")) resume.SalaryExpectation = decimal.Parse(line.Substring(9).Trim());
            }

            return resume;
        }

        // загрузка одного резюме
        private void btnLoadSingle_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = "Текстовые файлы (*.txt)|*.txt";
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    var resume = ParseResumeFile(dialog.FileName);
                    resumes.Add(resume);
                    UpdateResumesList();
                    MessageBox.Show($"Загружено резюме: {resume.Name}");
                }
            }
        }

        // загрузка нескольких резюме
        private void btnLoadMultiple_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = "Текстовые файлы (*.txt)|*.txt";
                dialog.Multiselect = true;
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    // Параллельная загрузка
                    var newResumes = dialog.FileNames.AsParallel()
                                                   .Select(ParseResumeFile)
                                                   .ToList();

                    resumes.AddRange(newResumes);
                    UpdateResumesList();
                    MessageBox.Show($"Загружено {newResumes.Count} резюме");
                }
            }
        }

        // загрузка всех резюме из папки
        private void btnLoadAll_Click(object sender, EventArgs e)
        {
            string folder = "Resumes";
            if (!Directory.Exists(folder))
            {
                MessageBox.Show("Папка с резюме не найдена");
                return;
            }

            var files = Directory.GetFiles(folder, "*.txt");

            // параллельная загрузка всех файлов
            var newResumes = files.AsParallel()
                                .Select(ParseResumeFile)
                                .ToList();

            resumes = newResumes;
            UpdateResumesList();
            MessageBox.Show($"Загружено {resumes.Count} резюме");
        }

        // генерация всех отчетов
        private void btnGenerateReports_Click(object sender, EventArgs e)
        {
            if (resumes.Count == 0)
            {
                MessageBox.Show("Нет загруженных резюме");
                return;
            }

            txtReports.Clear();

            // параллельное выполнение всех отчетов
            Task.WaitAll(
                Task.Run(() => ShowMostExperienced()),
                Task.Run(() => ShowLeastExperienced()),
                Task.Run(() => ShowCandidatesByCity()),
                Task.Run(() => ShowLowestSalary()),
                Task.Run(() => ShowHighestSalary())
            );
        }

        // Самый опытный кандидат
        private void ShowMostExperienced()
        {
            var candidate = resumes.AsParallel()
                                 .OrderByDescending(r => r.ExperienceYears)
                                 .First();

            AddReport($"Самый опытный кандидат:\n{candidate.Name} - {candidate.ExperienceYears} лет");
        }

        // Самый неопытный кандидат
        private void ShowLeastExperienced()
        {
            var candidate = resumes.AsParallel()
                                 .OrderBy(r => r.ExperienceYears)
                                 .First();

            AddReport($"Самый неопытный кандидат:\n{candidate.Name} - {candidate.ExperienceYears} лет");
        }

        // кандидаты из одного города
        private void ShowCandidatesByCity()
        {
            var cityGroups = resumes.AsParallel()
                                  .GroupBy(r => r.City)
                                  .Where(g => g.Count() > 1)
                                  .OrderByDescending(g => g.Count());

            string report = "Кандидаты из одного города:\n";
            foreach (var group in cityGroups)
            {
                report += $"{group.Key}: {string.Join(", ", group.Select(r => r.Name))}\n";
            }

            AddReport(report);
        }

        // кандидат с самыми низкими зарплатными требованиями
        private void ShowLowestSalary()
        {
            var candidate = resumes.AsParallel()
                                 .OrderBy(r => r.SalaryExpectation)
                                 .First();

            AddReport($"Самые низкие зарплатные требования:\n{candidate.Name} - {candidate.SalaryExpectation} руб.");
        }

        // кКеандидат с самыми высокими зарплатными требованиями
        private void ShowHighestSalary()
        {
            var candidate = resumes.AsParallel()
                                 .OrderByDescending(r => r.SalaryExpectation)
                                 .First();

            AddReport($"Самые высокие зарплатные требования:\n{candidate.Name} - {candidate.SalaryExpectation} руб.");
        }

        // обновление списка резюме
        private void UpdateResumesList()
        {
            lstResumes.Items.Clear();
            foreach (var resume in resumes)
            {
                lstResumes.Items.Add($"{resume.Name} - {resume.City} ({resume.ExperienceYears} лет)");
            }
        }

        // добавление отчета в текстовое поле
        private void AddReport(string text)
        {
            if (txtReports.InvokeRequired)
            {
                txtReports.Invoke(new Action(() =>
                {
                    txtReports.AppendText(text + Environment.NewLine + Environment.NewLine);
                }));
            }
            else
            {
                txtReports.AppendText(text + Environment.NewLine + Environment.NewLine);
            }
        }

        // очистка всех данных
        private void btnClear_Click(object sender, EventArgs e)
        {
            resumes.Clear();
            lstResumes.Items.Clear();
            txtReports.Clear();
        }
    }
}
