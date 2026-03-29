using System;

namespace SingleTonPattern
{
    sealed class SinglTonPattern
    {

         private SinglTonPattern(){ }

         // Here as you can see when every calss object is call our object will
        // be created thats why I going to give one condition that when my object is null than you will 
         //   create object
        private static SinglTonPattern instance; // = new SinglTonPattern(); I have remove from here 
        
        private static object instanceLock = new object();
        public static SinglTonPattern AccessSingleTon()
        {
            if (instance == null) // here have puted one constion because when two thrade come and waite for one thrare given the instance agin it come si first check it is null than goi inside it 
            {
                lock(instanceLock)    // why we are adding loc here because of when two threade come at one time than our Singleton pattern valiate that why we loc one thaed at a time
                {
                    if (instance == null)
                    {
                        instance = new SinglTonPattern();
                    }
                
                }
            }
            
           
            return instance;

        }

        public void CallFun()
        {
            Console.WriteLine("Hello world");
        }

    }
}