using System;

public class clsA
{
    public virtual void Print()
    {
        Console.WriteLine("Hi, I'm the print method of the base class A");
    }
}

public class clsB : clsA
{
    public override void Print()
    {
        Console.WriteLine("Hi, I'm the print method from the derived class B");
        base.Print();
    }
}

namespace MethodOverriding
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            //Create an object of Employee
            clsB ObjB= new clsB();
            ObjB.Print();
            Console.ReadKey();
        }
    }
}
