using System;

class clsPerson
{
    public int Id { get; set; }

    public string Name { get; set; }

    public int Age { get; set; }

    public clsPerson()
    {
        Id = -1;
        Name = "Empty";
        Age = 0;
    }

    public clsPerson(int Id, string Name, int Age)
    {
        this.Id = Id;
        this.Name = Name;
        this.Age = Age;
    }
}
namespace Multiple_Constructors_using_overloading
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Calling Parameterless Constructor");
            clsPerson Person1 = new clsPerson();
            Console.WriteLine("ID:= {0}", Person1.Id);
            Console.WriteLine("Name:= {0}", Person1.Name);
            Console.WriteLine("Age:= {0}", Person1.Age);

            Console.WriteLine("\n\nCalling Parameterized Constructor");

            clsPerson Person2 = new clsPerson(10, "Abdelrhman Fawzy", 30);
            Console.WriteLine("ID:= {0}", Person2.Id);
            Console.WriteLine("Name:= {0}", Person2.Name);
            Console.WriteLine("Age:= {0}", Person2.Age);

            Console.ReadKey();

        }
    }
}
