using System;

public class clsPerson
{
    //properties

    public int Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Title { get; set; }

    //read only property
    public string FullName
    {
        //Get  is used for Reading field
        get
        {
            return FirstName + " " + LastName;
        }
    }
}

public class clsEmployee : clsPerson
{
   
    public float Salary { get; set; }
    public string DepartmentName { get; set; }

    public void IncreaseSalaryBy(float Amount)
    {
        Salary += Amount;
    }
}

namespace Inheritance
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //create an object of Employee
            clsEmployee Employee1 = new clsEmployee();

            Console.WriteLine("Accessing Object1 (Employee1):\n");

            //the following inherited from base class person
            Employee1.Id = 10;
            Employee1.Title = "Engineer";
            Employee1.FirstName = "Abdelrhman";
            Employee1.LastName = "Fawzy";

            // the following are from derived class employee

            Employee1.DepartmentName = "IT";
            Employee1.Salary = 5000;

            Console.WriteLine("Id:= {0}", Employee1.Id);
            Console.WriteLine("Title:= {0}", Employee1.Title);
            Console.WriteLine("Full Name:= {0}", Employee1.FullName);
            Console.WriteLine("Department Name:= {0}", Employee1.DepartmentName);
            Console.WriteLine("Salary:= {0}", Employee1.Salary);

            Employee1.IncreaseSalaryBy(100);
            Console.WriteLine("Salary after increase:= {0}", Employee1.Salary);


            Console.ReadKey();
        }
    }
}
