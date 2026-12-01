namespace ConsoleApp10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q01
            //DeliveryAddress d1 = new DeliveryAddress();
            //d1.city = "damanhour";
            //d1.street = "15";
            //DeliveryAddress d2 = d1;
            //d2.city = "Alex";
            //d1.city = "AAA";
            //Console.WriteLine(d1.city);
            //Console.WriteLine(d2.city);
            //كل واحد هيبقي مستقل مش هيؤثروا علي بعض
            Customer c1 = new Customer();
            c1.Name = "Test";
            Customer c2 = c1;
            c2.Name = "Test1111";
            Console.WriteLine(c1.Name);
            Console.WriteLine(c2.Name);
            // بتاثر علي بعض لانهم نفس بعض ف heap
            #endregion
            #region Q02

            #endregion
        }
    }
}
