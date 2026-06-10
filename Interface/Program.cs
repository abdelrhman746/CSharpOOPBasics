using System;

public interface IPerson
{
    string FirstName { get; set; }
    string LastName { get; set; }

    void introduce();

    void Print();

    string To_String();
}

public abstract class Person : IPerson
{
    public string FirstName { get; set; }

    public string LastName { get; set; }

    public abstract void introduce();

    public void SayGoodbye()
    {
        Console.WriteLine("Goodbye!");
    }

    public void Print()
    {
        Console.WriteLine($"First Name: {FirstName}, Last Name: {LastName}");
    }

    public string To_String()
    {
        return $"First Name: {FirstName}, Last Name: {LastName}";
    }

    public void SendEmail()
    {
        Console.WriteLine("Email sent!");
    }
}
namespace Interface
{
    internal class Program
    {
        static void Main(string[] args)
        {
        }
    }
}
