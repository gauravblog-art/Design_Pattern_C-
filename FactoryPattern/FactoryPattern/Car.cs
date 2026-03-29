using FactoryPattern;

namespace FactoryPattern
{
    public class Car: IVehicle
    {
        public string VehicleType()
        {
            
            return "CAR";
        }

        public int NumberOfWheels()
        {
            return 4;
        }
        
    }
}