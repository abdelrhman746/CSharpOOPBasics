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
}

namespace Parameter_less_Constructor
{
    internal class Program
    {
        static void Main(string[] args)
        {
            clsPerson Person1 = new clsPerson();

            Console.WriteLine("Person1 Id:= {0} ", Person1.Id);
            Console.WriteLine("Person1 Name:= {0} ", Person1.Name);
            Console.WriteLine("Person1 Age:= {0} ", Person1.Age);

            Console.ReadKey();

        }
    }
}
