using System;

public class Person
{
    public string Name { get; set; }
    public int Age { get; set; }

    public void Introduce()
    {
        Console.WriteLine($"Hi, I'm {Name} and I'm {Age} years old.");
    }
}

public class Employee : Person
{
    public string EmployeeId { get; set; }
    public decimal Salary { get; set; }
    public void Work()
    {
        Console.WriteLine($"Employee with ID {EmployeeId} and salary {Salary:C} is working.");
    }
}

public class Doctor : Employee
{
    public string Specialty { get; set; }
    public void Heal()
    {
        Console.WriteLine($"Doctor {Name} with ID {EmployeeId}, salary {Salary}, and speciality {Specialty}");
    }
}
namespace MultiLevelInheritance
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Doctor doctor = new Doctor();
            doctor.Name = "Dr. Smith";
            doctor.Age = 45;
            doctor.EmployeeId = "123";
            doctor.Salary = 150000m;
            doctor.Specialty = "Cardiology";
            doctor.Introduce();//Output: Hi, I'm Dr. Smith and I'm 45 years old.
            doctor.Work();//Output: Employee with ID 123 and salary $150,000.00 is working.
            doctor.Heal();//Output: Doctor Dr. Smith with ID 123, salary $150,000.00, and speciality Cardiology

            Console.ReadKey();
        }
    }
}
