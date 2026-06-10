using System;

public class clsPerson
{
    public string Name { get; set; }
    public int Age { get; set; }

    public void Greet()
    {
        Console.WriteLine($"Hi, my name is {Name} and I am {Age} years old.");
    }
}

public class clsEmployee : clsPerson
{
    public string Company { get; set; }
    public decimal Salary { get; set; } 

    public void Work()
    {
        Console.WriteLine($"I work at {Company} and earn {Salary:C} per year.");
    }
}

namespace Upcasting_and_Downcasting
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Upcasting 
            clsEmployee Employee1 =new clsEmployee { Name = "Alice", Age = 30, Company = "TechCorp", Salary = 80000 };
            clsPerson person = Employee1;
            person.Greet(); // Output: Hi, my name is Alice and I am 30 years old.

            //Downcasting

            clsPerson Person2 = new clsEmployee { Name = "Bob", Age = 25, Company = "InnovateInc", Salary = 60000 };

            clsEmployee Employee2 = (clsEmployee)Person2;

            Employee2.Work(); // Output: I work at InnovateInc and earn $60,000.00 per year.

            //Invalid downcasting - throws InvalidCastException at runtime

            //clsPerson Person3 = new clsPerson { Name = "Charlie", Age = 40 };

            //clsEmployee Employee3 = (clsEmployee)Person3; // Runtime exception: InvalidCastException

            Console.ReadKey();
        }
    }
}
