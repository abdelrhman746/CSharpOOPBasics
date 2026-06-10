using System;
using System.Security.Cryptography;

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

public class User : Person
{
    public string Username { get; set; }
    public string Password { get; set; }
    public int permission { get; set; }
    
    public void Info()
    {
        Console.WriteLine($"User: {Username} and Password {Password}.");
    }
}
namespace Hierarical_Inheritance
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Employee Employee1 = new Employee();
            Employee1.Name = "John";
            Employee1.Age = 35;
            Employee1.EmployeeId = "123";
            Employee1.Salary = 50000.00M;
            Console.WriteLine("Employee :");
            Employee1.Introduce();// Output: Hi, my name is john and I'm 35 years old.
            Employee1.Work();// Output: Employee with ID 123 and salary $50,000.00 is working.

            User User1 = new User();
            User1.Name = "Ali";
            User1.Age = 45;
            User1.Username = "User1";
            User1.Password = "1234";

            Console.WriteLine("\nUser :");
            User1.Introduce();// Output: Hi, my name is Ali and I'm 45 years old.
            User1.Info();// Output: User: User1 and Password 1234.

            Console.ReadKey();

        }
    }
}
