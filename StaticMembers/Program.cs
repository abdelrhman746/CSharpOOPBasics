using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StaticMembers
{
    class clsA
    {
        public int x1;
        // x2 is shared for all object because it is on the class level
        public static int x2;

        public int Method1()
        {
            //not static method can access the static members
            return x1+x2;
        }

        public static int Method2()
        {
            //static method cannot access the non-static members because there is no object
            //static members are called at the class level.
            //return clsA.x1+x2;
            return x2;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            clsA objA1= new clsA();
            clsA objA2= new clsA();

            //x2 is shared for all objects because it is on the class level, you can access it
            //using the class name.
            objA1.x1 = 7;
            objA2.x1 = 10;
            clsA.x2 = 100;
            Console.WriteLine("objA1.x1:={0}",objA1.x1);
            Console.WriteLine("objA2.x1:={0}", objA2.x1);
            Console.WriteLine("objA1.method1:={0}", objA1.Method1());
            Console.WriteLine("objA2.method1:={0}", objA2.Method1());

            //Method2 cannot be accessed through object, only through the class itself.
            //Console.WriteLine(objA1.Method2());
            Console.WriteLine("clsA.method2:={0}", clsA.Method2());

            Console.WriteLine("static x2:={0}", clsA.x2);
            Console.ReadKey();
        }
    }
}
