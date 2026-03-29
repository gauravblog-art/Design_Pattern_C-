using System;

namespace AbstractFactoryPattern
{
    public class SuzukiBike : IBike
    {
        public void ManufactureBike()
        {
            Console.WriteLine("Suzuki Bike has Creeted.....");  
        }
        
    }

    public class HondaBike : IBike
    {
        public void ManufactureBike()
        {
            Console.WriteLine("Honda Bike has Creeted.....");
        }
    }
    
    public interface IBike
    {
        void ManufactureBike();
    }
}