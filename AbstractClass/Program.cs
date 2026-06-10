using System;

public abstract class  Person
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public abstract void Introduce();

    public void SayGoodbye()
    {
        Console.WriteLine("Goodbye!");
    }
}

public class  Employee : Person
{
    public int EmployeeID { get; set; }
    public override void Introduce()
    {
        Console.WriteLine($"Hi, my name is {FirstName} {LastName}, and my employee ID is {EmployeeID}.");
    }
}
namespace AbstractClass
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //You cannot create an object of an abstract class, but you only inherit it
            //Person Person1=new Person();

            Employee Employee1 = new Employee();
            Employee1.FirstName = "John";
            Employee1.LastName = "Doe";
            Employee1.EmployeeID = 123;
            Employee1.Introduce();// Output: Hi, my name is John Doe, and my employee ID is 123.
            Employee1.SayGoodbye();// Output: Goodbye!

            Console.ReadKey();

        }
    }
}
