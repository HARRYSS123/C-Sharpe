namespace _10Demo_Cmath
{
    public class Cmath
    {

        

        public void Add(int a,int b)
        {
            Console.WriteLine($"Addition of 2 numbers : {a + b}");
        } 

        public void sub(int a,int b)
        {
            Console.WriteLine($"Subtraction of 2 numbers : {a - b}");
        }

        public void mul(int a , int b)
        {
            Console.WriteLine($"Multiplication  of 2 numbers :{a * b}");
        }

        public void div(int a,int b)
        {
            Console.WriteLine($"Division of 2 numbers : {a / b}");
        }

        public void square(int a)
        {
            Console.WriteLine($"Square root : {a*a}");
        }
    }

    public class Output
    {
        public static void Main()
        {
            Output op = new Output();
            op.WrapperDemo();
        }

        public void WrapperDemo()
        {
            Cmath cm = new Cmath();
            cm.Add(1,2);
            cm.sub(5,3);
            cm.mul(3,4);
            cm.div(8,4);
            cm.square(5);
        }
    }
}
