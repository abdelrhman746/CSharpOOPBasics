using System;

class clsPerson
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Age { get; set; }
    public string UserName { get; set; }
    public string Password { get; set; }

    public clsPerson(int Id, string Name, int Age)
    {
        this.Id = Id;
        this.Name = Name;
        this.Age = Age;
    }


    public static clsPerson Find(int Id)
    {
        //we will simulate the result for now, later on we will connect to database and make the search by the given ID
        if (Id == 10)
        {
            return new clsPerson(10, "Abdelrhman Fawzy", 30);
        }
        else
        {
            return null;
        }
    }

    public static clsPerson Find(string UserName, string Password)
    {
        //we will simulate the result for now, later on we will connect to database and make the search by the given UserName and Password
        if (UserName == "user1" && Password == "p1234")
        {
            return new clsPerson(10, "Abdelrhman Fawzy", 30);
        }
        else
        {
            return null;
        }
    }

}
namespace RealApplicationOfConstructorsStaticMethods
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //clsPerson Person1 =new clsPerson(10,"Abdelrhman Fawzy", 30);

            Console.WriteLine("Finding Person1 by ID.");
            
            clsPerson Person1 = clsPerson.Find(10);

            if (Person1 != null)
            {
                Console.WriteLine("ID:= {0} ", Person1.Id);
                Console.WriteLine("Name:= {0} ", Person1.Name);
                Console.WriteLine("Age:= {0} ", Person1.Age);
            }
            else
            {
                Console.WriteLine("Person Not find the person by the given ID");
            }

            Console.WriteLine("\n\nFinding Person2 by UserName and Password.");

            clsPerson Person2 = clsPerson.Find("user1", "p1234");

            if (Person2 != null)
            {
                Console.WriteLine("ID:= {0} ", Person2.Id);
                Console.WriteLine("Name:= {0} ", Person2.Name);
                Console.WriteLine("Age:= {0} ", Person2.Age);
            }
            else
            {
                Console.WriteLine("Person Not find the person by the given UserName and Password");
            }

            Console.ReadKey();
        }
    }
}
