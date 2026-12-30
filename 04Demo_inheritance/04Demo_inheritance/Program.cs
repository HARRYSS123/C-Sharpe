namespace _04Demo_inheritance
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }

    }

    public class Base
    {
        public void display()
        {
            Console.WriteLine("Base Class display is called");
        }
        public virtual void greet(String name)
        {
            Console.WriteLine($"hello,{name}");
        }


    }

    public class Derived : Base
    {
        public new void display()
        {
            Console.WriteLine("This is Derived Class ");
        }

        public override void greet(string name)
        {
            Console.WriteLine($"This is Derived Greet {name}");
        }
    }
}
