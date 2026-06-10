using System;

public class OuterClass
{
    private int outerVariable;

    public OuterClass(int outerVariable)
    {
        this.outerVariable = outerVariable;
    }

    public void OuterMethod()
    {
        Console.WriteLine("Outer method called.");
    }

    public class InnerClass
    {
        private int innerVariable;
        public InnerClass(int innerVariable)
        {
            this.innerVariable = innerVariable;
        }
        public void InnerMethod()
        {
            Console.WriteLine("Inner method called with innerVariable =" + innerVariable);
        }

        public void AccessOuterClass(OuterClass outer)
        {
            Console.WriteLine("Accessing outer variable: " + outer.outerVariable);
        }
    }
}

namespace Nested_Classes
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //create an instance of OuterClass
            OuterClass outer = new OuterClass(30);

            //create an instance of InnerClass
            OuterClass.InnerClass inner = new OuterClass.InnerClass(100);

            //call methods on the instances
            outer.OuterMethod(); // prints: Outer method called.
            inner.InnerMethod(); // prints: Inner method called with innerVariable = 100
            inner.AccessOuterClass(outer); // prints: Accessing outer variable: 30

            Console.ReadKey();

        }
    }
}
