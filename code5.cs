using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp10
{
    public enum EmploymentStatus
    {
        Active,
        OnLeave,
        Terminated
    }
    public class Employee
    {
        public string Name;
        public DateTime? HireDate;
        public EmploymentStatus Status;

        public int GetYearsWorked()
        {
            if (HireDate.HasValue)
            {
                return DateTime.Now.Year - HireDate.Value.Year;
            }
            return -1;
        }
        public override string ToString()
        {
            string experience = GetYearsWorked() == -1 ? "не указан" : GetYearsWorked().ToString();
            return $"{Name}, статус: {Status}, стаж: {experience}";
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            var emp = new Employee
            {
                Name = "Пётр",
                HireDate = new DateTime(2020, 3, 15),
                Status = EmploymentStatus.Active
            };
            Console.WriteLine(emp.GetYearsWorked());
            emp.HireDate = null;
            Console.WriteLine(emp.GetYearsWorked());
            Console.WriteLine(emp);
        }
    }
}
