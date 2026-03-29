namespace AbstractFactoryPattern
{
  internal class Program
  {
    public static void Main(string[] args)
    {
      // this supose is my client 
      IVehicleCompany Vehicle_Honda = new Honda();
      ICar Honda_car = Vehicle_Honda.GetCar();
      IBike Honda_bike = Vehicle_Honda.GetBike();
      Honda_car.ManufactureCar();
      Honda_bike.ManufactureBike();
      
      
      // For Suziki Car and Bike
      
      IVehicleCompany Vahicle_Suziki = new Suzuki();
      ICar suzuki_car = Vahicle_Suziki.GetCar();
      IBike suzuki_Bike = Vahicle_Suziki.GetBike();
      suzuki_car.ManufactureCar();
      suzuki_Bike.ManufactureBike();


    }
  }
}