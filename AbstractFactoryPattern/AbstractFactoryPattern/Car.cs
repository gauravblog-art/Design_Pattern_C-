

using System;

namespace AbstractFactoryPattern
{
    
    public class HondaCar : ICar 
    {

        public void ManufactureCar()
        {
           Console.WriteLine(("Honda is created ...."));
        }
    }

    public class SuzukiCar : ICar
    {
        public void ManufactureCar()
        {
            Console.WriteLine("Suzuki Car is Created.....");
        }
    }
    
    
    
    public interface ICar
    {
        void ManufactureCar();
    }
}