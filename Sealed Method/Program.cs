using System;

public class  Person
{
    public virtual void Greet()
    {
        Console.WriteLine("The person says hello.");
    }
}

public class Employee : Person
{
    public sealed override void Greet()
    {
        Console.WriteLine("The employee says hello.");
    }
}

public class  Manager : Employee
{
    //This will produce a compile-time error because the Greet method in Employee is sealed
    public override void Greet()
    {
        Console.WriteLine("The manager says hello.");
    }
}

namespace Sealed_Method
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Person person = new Person();
            person.Greet(); // Output: The person says hello.

            Employee employee = new Employee();
            employee.Greet(); // Output: The employee says hello.

            Manager manager = new Manager();
            manager.Greet(); // This will not compile due to the sealed method in Employee

            Console.ReadLine();


        }
    }
}
