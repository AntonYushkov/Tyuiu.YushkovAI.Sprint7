using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.YushkovAI.Sprint7.Project.V6.Lib;
namespace Tyuiu.YushkovAI.Sprint7.Project.V6.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void CheckValidLoadPatients()
        {
            DataService ds = new DataService();
            string path = Path.Combine(AppContext.BaseDirectory, "Patients.csv");
            List<Patient> patients = ds.LoadPatients(path);
            string[] res = new string[patients.Count];
            for (int i = 0; i < patients.Count; i++)
            {
                res[i] = patients[i].LastName;
            }
            string[] wait = { "Иванова", "Петров", "Фомин", "Иванов", "Смирнова" };
            CollectionAssert.AreEqual(wait, res);
        }
    }
}
