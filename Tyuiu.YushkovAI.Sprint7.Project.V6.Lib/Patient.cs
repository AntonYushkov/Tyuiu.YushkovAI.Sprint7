namespace Tyuiu.YushkovAI.Sprint7.Project.V6.Lib
{
    public class Patient
    {
        public int Number { get; set; }
        public string LastName { get; set; } = "";
        public string FirstName { get; set; } = "";
        public string Patronymic { get; set; } = "";
        public DateTime BirthDate { get; set; }
        public string Doctor { get; set; } = "";
        public string Position { get; set; } = "";
        public string Speciality { get; set; } = "";
        public string Diagnosis { get; set; } = "";
        public bool Outpatient { get; set; }
        public int Days { get; set; }
        public bool Registered { get; set; }
        public string Note { get; set; } = "";

        public string FullName => (LastName + " " + FirstName + " " + Patronymic).Trim();
    }
}
