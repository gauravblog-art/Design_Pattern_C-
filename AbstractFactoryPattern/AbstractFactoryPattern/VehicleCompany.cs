namespace AbstractFactoryPattern
{
    public class Honda : IVehicleCompany
    {
        public ICar GetCar()
        {
            return new HondaCar();

        }

        public IBike GetBike()
        {
            return new HondaBike();
        }
    }
    
    public class Suzuki : IVehicleCompany
    {
        public ICar GetCar()
        {
            return new SuzukiCar();
        }

        public IBike GetBike()
        {
            return new SuzukiBike();
        }
    }
    
    public interface IVehicleCompany
    {
        ICar GetCar();
        IBike GetBike();
    }
}