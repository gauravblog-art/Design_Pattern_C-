using System;
using FactoryPattern;

namespace FactoryPattern
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Enter the  Vahicle Type : ");
            string userinput = Console.ReadLine();
            
            IVehicle Type = VahicleFactory.GetVehicle(userinput);

            Console.WriteLine(Type.);
        }
    }
}