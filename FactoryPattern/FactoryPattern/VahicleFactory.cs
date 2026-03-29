using System;
using FactoryPattern;

namespace FactoryPattern
{
    public class VahicleFactory
    {
       
        
        public static IVehicle GetVehicle(string obj)
        {
            IVehicle ObjectType = null;

            if (obj.ToLower().Equals("car"))
            {
                 ObjectType = new Car();
            }
            else if (obj.ToLower().Equals("Bike"))
            {
                ObjectType = new Bike();
            }

            return ObjectType;


        }
    }
}