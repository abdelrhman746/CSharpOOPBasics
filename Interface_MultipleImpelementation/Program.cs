using System;

public interface IPerson
{
    string FirstName { get; set; }
    string LastName { get; set; }

    void Introduce();

    void Print();

    string To_String();
}

public interface ICommunicate
{
    void CallPhone();

    void SendEmail(string Title,string Body);

    void SendSms(string Title, string Body);

    void SendFax(string Title, string Body);
}

public abstract class Person : IPerson,ICommunicate
{
    public string FirstName { get; set; }
    public string LastName { get; set; }

    public int EmployeeId { get; set; }

    public abstract void Introduce();

    public void SayGoodbye()
    {
        Console.WriteLine("Goodbye!");
    }

    public  void Print()
    {
        Console.WriteLine("Hi I'm the print method");
    }


    public  string To_String()
    {
        return "Hi I'm the To_String method";
    }

    public  void CallPhone()
    {
        Console.WriteLine("Phone Called :-)");
    }

    public  void SendEmail(string Title, string Body)
    {
        Console.WriteLine("Email Sent :-)");
    }

    public  void SendSms(string Title, string Body)
    {
        Console.WriteLine("SMS Sent :-)");
    }

    public  void SendFax(string Title, string Body)
    {
        Console.WriteLine("Fax Sent :-)");
    }
}

public class Employee : Person
{
    public override void Introduce()
    {
        Console.WriteLine($"Hi, my name is {FirstName} {LastName}, and my employee ID is {EmployeeId}.");
    }
}
namespace Interface_MultipleImpelementation
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //You cannot create an object of an Interface, you can only Implement it.
            // IPerson Person1 = new IPerson();

            Employee employee = new Employee();
            employee.FirstName = "Abdelrhman";
            employee.LastName = "Fawzy";
            employee.EmployeeId = 123;
            employee.Introduce(); // Output: "Hi, my name is John Doe, and my employee ID is 123."
            employee.SayGoodbye(); // Output: "Goodbye!"
            employee.Print();
            employee.CallPhone();
            employee.SendEmail("hi", "Body");
            employee.SendSms("hi", "Body");
            employee.SendFax("hi", "Body");

            Console.ReadKey();
        }
    }
}
