using System.Globalization;
using System.Text;
using Microsoft.VisualBasic.FileIO;
namespace Tyuiu.YushkovAI.Sprint7.Project.V6.Lib
{
    public class DataService
    {
        private const string Header = "Номер;Фамилия;Имя;Отчество;Дата рождения;ФИО врача;Должность;Специализация;Диагноз;Амбулаторное лечение;Дней нетрудоспособности;Диспансерный учёт;Примечание";

        public List<Patient> LoadPatients(string path)
        {
            List<Patient> patients = new List<Patient>();
            using TextFieldParser reader = new TextFieldParser(path, Encoding.UTF8);
            reader.SetDelimiters(";");
            reader.TrimWhiteSpace = false;
            if (reader.ReadLine() != Header)
            {
                throw new InvalidDataException("Проверьте заголовок и порядок столбцов в CSV.");
            }

            while (!reader.EndOfData)
            {
                long line = reader.LineNumber;
                string[]? fields;
                try
                {
                    fields = reader.ReadFields();
                }
                catch (MalformedLineException)
                {
                    throw new InvalidDataException($"Строка {line}. Проверьте кавычки и разделители.");
                }

                if (fields == null || fields.Length != 13 ||
                    !int.TryParse(fields[0], out int number) ||
                    !DateTime.TryParseExact(fields[4], "dd.MM.yyyy", CultureInfo.InvariantCulture,
                        DateTimeStyles.None, out DateTime birthDate) ||
                    !int.TryParse(fields[10], out int days) ||
                    (fields[9] != "Да" && fields[9] != "Нет") ||
                    (fields[11] != "Да" && fields[11] != "Нет"))
                    throw new InvalidDataException($"Строка {line}. Проверьте 13 полей, дату, числа и отметки «Да» или «Нет».");

                Patient patient = new Patient
                {
                    Number = number,
                    LastName = fields[1],
                    FirstName = fields[2],
                    Patronymic = fields[3],
                    BirthDate = birthDate,
                    Doctor = fields[5],
                    Position = fields[6],
                    Speciality = fields[7],
                    Diagnosis = fields[8],
                    Outpatient = fields[9] == "Да",
                    Days = days,
                    Registered = fields[11] == "Да",
                    Note = fields[12]
                };
                string error = CheckPatient(patient, patients);
                if (error != "")
                    throw new InvalidDataException($"Строка {line}. {error}");
                patients.Add(patient);
            }
            return patients;
        }

        public string CheckPatient(Patient patient, List<Patient> patients, Patient? previous = null)
        {
            if (patient.Number < 1)
            {
                return "Номер карты должен быть положительным.";
            }
            foreach (Patient item in patients)
            {
                if (item != previous && item.Number == patient.Number)
                {
                    return "Такой номер карты уже есть.";
                }
            }
            if (string.IsNullOrWhiteSpace(patient.LastName) || string.IsNullOrWhiteSpace(patient.FirstName))
            {
                return "Заполните фамилию и имя пациента.";
            }
            if (patient.BirthDate < new DateTime(1900, 1, 1) || patient.BirthDate.Date > DateTime.Today)
            {
                return "Укажите дату рождения с 01.01.1900 по сегодняшний день.";
            }
            if (string.IsNullOrWhiteSpace(patient.Doctor) || string.IsNullOrWhiteSpace(patient.Diagnosis))
            {
                return "Заполните ФИО врача и диагноз.";
            }
            if (patient.Days < 0)
            {
                return "Количество дней не может быть отрицательным.";
            }
            return "";
        }

        private string[] GetFields(Patient patient)
        {
            return new string[]
            {
                patient.Number.ToString(), patient.LastName, patient.FirstName, patient.Patronymic,
                patient.BirthDate.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture),
                patient.Doctor, patient.Position, patient.Speciality, patient.Diagnosis,
                patient.Outpatient ? "Да" : "Нет", patient.Days.ToString(),
                patient.Registered ? "Да" : "Нет", patient.Note
            };
        }

        public void SavePatients(string path, List<Patient> patients)
        {
            string temporary = path + "." + Path.GetRandomFileName();
            try
            {
                using (StreamWriter writer = new StreamWriter(temporary, false, new UTF8Encoding(true)))
                {
                    writer.WriteLine(Header);
                    foreach (Patient patient in patients)
                    {
                        string[] fields = GetFields(patient);
                        for (int i = 0; i < fields.Length; i++)
                        {
                            fields[i] = "\"" + fields[i].Replace("\"", "\"\"") + "\"";
                        }
                        writer.WriteLine(string.Join(";", fields));
                    }
                }
                File.Move(temporary, path, true);
            }
            finally
            {
                if (File.Exists(temporary))
                {
                    File.Delete(temporary);
                }
            }
        }

        public List<Patient> FindPatients(List<Patient> patients, string search, bool outpatient, bool registered,
            string birthDate = "")
        {
            List<Patient> result = new List<Patient>();
            string query = search.Trim();
            string date = birthDate.Trim();
            foreach (Patient patient in patients)
            {
                if (outpatient && !patient.Outpatient || registered && !patient.Registered)
                {
                    continue;
                }

                string[] fields = GetFields(patient);
                if (!fields[4].Contains(date))
                {
                    continue;
                }

                string text = string.Join(" ", fields);
                if (text.Contains(query, StringComparison.OrdinalIgnoreCase))
                {
                    result.Add(patient);
                }
            }
            return result;
        }

        public Statistics GetStatistics(List<Patient> patients)
        {
            Statistics stats = new Statistics();
            foreach (Patient patient in patients)
            {
                int days = patient.Days;
                if (stats.Count == 0 || days < stats.Minimum)
                {
                    stats.Minimum = days;
                }
                if (days > stats.Maximum)
                {
                    stats.Maximum = days;
                }
                stats.Count++;
                stats.Sum += days;

                if (days == 0) stats.Groups[0]++;
                else if (days <= 7) stats.Groups[1]++;
                else if (days <= 14) stats.Groups[2]++;
                else stats.Groups[3]++;
            }
            if (stats.Count > 0)
            {
                stats.Average = (double)stats.Sum / stats.Count;
            }
            return stats;
        }
    }

    public class Statistics
    {
        public int Count { get; set; }
        public long Sum { get; set; }
        public int Minimum { get; set; }
        public int Maximum { get; set; }
        public double Average { get; set; }
        public int[] Groups { get; } = new int[4];
    }
}
