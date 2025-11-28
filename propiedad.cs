using System;
namespace propieda
{
    class Person
    {
        public string Name
        { get; set; }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Person myObj = new Person();
            myObj.Name = "Kaleth";
            Console.WriteLine(myObj.Name);
        }
    }
}