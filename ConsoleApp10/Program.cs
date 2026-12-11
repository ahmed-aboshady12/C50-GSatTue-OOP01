using System.Security.Principal;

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
            //Customer c1 = new Customer();
            //c1.Name = "Test";
            //Customer c2 = c1;
            //c2.Name = "Test1111";
            //Console.WriteLine(c1.Name);
            //Console.WriteLine(c2.Name);
            // بتاثر علي بعض لانهم نفس بعض ف heap
            #endregion
            #region Q02
            //a) Identify at least three problems with this design from an encapsulation perspective.
            //1 اي شخص من خارج الكلاس ممكن يعدل فيه
            //2 اي قيمه خطأ ممكن تتحط مش هنعرف نتحكم في القيم
            //3 مش هنعرف نمنع التعديل علي القيم
            // 4 مش هنعرف نتحكم في الكلاس صح
            //b) How can private fields and public properties improve this design?
            //  عن طريق ان نغير القيم ل برايفت و نحدد حد للاستخدام الي هو نحدد قيم معيده او نمنع عن ناس و نلغي حاجات و كدا
            #endregion
            DeliveryAddress d1 = new DeliveryAddress("Damanhour", "shazly", 15);
            Console.WriteLine(d1.getFullAdress());
            DeliveryAddress d2 = d1;
            d2.city = "Alex";
            d2.BuildingNumber = 1;
            Console.WriteLine(d2.getFullAdress());
        }
    }
}
