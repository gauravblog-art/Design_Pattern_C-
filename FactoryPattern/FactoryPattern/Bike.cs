using FactoryPattern;

namespace FactoryPattern
{
    public class Bike: IVehicle
    {
        public string VehicleType()
        {
            
            return "Bike";
        }

        public int NumberOfWheels()
        {
            return 2;
        }
    }
}