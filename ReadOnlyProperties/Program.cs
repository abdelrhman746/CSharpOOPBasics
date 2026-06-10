using System;

class clsEmployee
{
    //Private fields
    private int _ID;
    private string _Name = string.Empty;

    //ID Property Declaration as ReadOnly
    public int ID
    {
        //Get is use for Reading field
        get
        {
            return _ID;
        }
    }

    //Name Property Declaration
    public string Name
    {
        //Get is use for Reading field
        get
        {
            return _Name;
        }
        //Set is use for Writing field
        set
        {
            _Name = value;
        }
    }
}

namespace ReadOnlyProperties
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Create an object of clsEmployee class.
            clsEmployee Employee1 = new clsEmployee();

            //Employee1.ID = 7;

            Employee1.Name = "Abdelrhman Fawzy ";

            Console.WriteLine("Employee ID:={0} ", Employee1.ID);

            Console.WriteLine("Employee Name:{0} ", Employee1.Name);

            Console.ReadKey();

        }
    }
}
