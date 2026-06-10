using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{

    class clsPerson
    {
        //Field
        public string FirstName;
        public string LastName;

        //Method
        public string FullName()
        {
            return FirstName + ' ' + LastName;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            //Create object from class 
            clsPerson Person1 = new clsPerson();

            Console.WriteLine("Accessing Object 1 (Person1):");
            Person1.FirstName = "Abdelrhman";
            Person1.LastName = "Fawzy";
            Console.WriteLine(Person1.FullName());

            //Create another object from class
            clsPerson Person2 = new clsPerson();

            Console.WriteLine("\nAccessing Object 2 (Person2):");
            Person2.FirstName = "Maher";
            Person2.LastName = "Ahmed";
            Console.WriteLine(Person2.FullName());

            Console.ReadKey();

        }
    }
}
