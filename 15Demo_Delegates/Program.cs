namespace _15Demo_Delegates
{
    public delegate void MyDelegate();
    public delegate void MyDelegate2();

    public delegate void MyDel3();

    internal class Program
    {
        static void Main(string[] args)
        {
            MyDelegate obj = new MyDelegate(show);
            obj();
            MyDelegate2 obj2 = new MyDelegate2(hi);
            obj2();
            MyDelegate obj3 = new MyDelegate(harsh);
            obj3();
            MyClass cobj = new MyClass();

            MyDelegate obj4 = new MyDelegate(cobj.show);
            obj4();
            //MyDelegate2 obj5 = new MyDelegate2(cobj.foo);
            MyDelegate obj6 = new MyDelegate(MyClass.welcome);
            obj6();
        }

        static void show()
        {
            Console.WriteLine("HI");
        }

        static void hi()
        {
            Console.WriteLine("Your are so Gorgeous...");
        }

        static void harsh()
        {
            Console.WriteLine("My Shreee");
        }
    }

    public class MyClass
    {
        public void show()
        {
            Console.WriteLine("Show");
        }

        public void foo(int sID)
        {
            Console.WriteLine($"Foo is:{sID}");
        }

        public static void welcome()
        {
            Console.WriteLine("Harry ...");
        }
    }
}
