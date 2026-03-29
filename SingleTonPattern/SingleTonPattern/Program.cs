namespace SingleTonPattern
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            SinglTonPattern  obj = SinglTonPattern.AccessSingleTon();   
            SinglTonPattern  obj1 = SinglTonPattern.AccessSingleTon();   
            SinglTonPattern  obj2 = SinglTonPattern.AccessSingleTon();
            
            obj.CallFun();
        }
    }
}