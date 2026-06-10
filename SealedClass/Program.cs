using System;


namespace SealedClass
{
    sealed class clsA
    {

    }

    //trying to inherit sealed class
    //Error code
    class clsB : clsA
    {
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            //Create an object of class B
            clsB B1 = new clsB();

            Console.ReadKey();

        }
    }
}
