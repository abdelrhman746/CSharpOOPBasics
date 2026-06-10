using System;

class clsEmployee
{
    //ID Property
    public int ID 
    { 
        get; 
        set; 
    }

    //Name Property Declaration
    public string Name 
    { 
        get; 
        set;
    }
}

namespace AutoImplementedProperties
{
    internal class Program
    {
        
        static void Main(string[] args)
        {
            //Create an object of clsEmployee class.
            clsEmployee Employee1 = new clsEmployee();

            Employee1.ID = 7;

            Employee1.Name = "Abdelrhman Fawzy ";

            Console.WriteLine("Employee ID:={0} ", Employee1.ID);

            Console.WriteLine("Employee Name:{0} ", Employee1.Name);

            Console.ReadKey();
        }
    }
}
