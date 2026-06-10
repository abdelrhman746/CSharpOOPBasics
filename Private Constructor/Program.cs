using System;

static class Settings
{
    public static int DayNumber
    {
        get
        {
            return DateTime.Today.Day;
        }
    }

    public static string DayName
    {
        get
        {
            return DateTime.Today.DayOfWeek.ToString();
        }
    }

    public static string ProjectPath
    {
        get;
        set;
    }

    // this is a private constructor to prevent creating object from this class
    //private Settings()
    //{

    //}
}

namespace Private_Constructor
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //you cannot create an object here because class has private constructor
            //Settings Obj1 = new Settings();


            // Read static Properties.

            Console.WriteLine("Day Number: {0}", Settings.DayNumber);
            Console.WriteLine("Day Name: {0}", Settings.DayName);

            //Change the value of the static bool property.

            Settings.ProjectPath = @"C:\MyProjects\";
            Console.WriteLine("Project Path: {0}", Settings.ProjectPath);

            Console.ReadKey();
        }
    }
}
