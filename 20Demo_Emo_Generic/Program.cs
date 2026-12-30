namespace _20Demo_Emo_Generic
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }

    public class cmath
    {
        //genaric Method 
        public void swap<T>(T x, T y)
        {
            T temp;
            temp = x;
            y = x;
            y = temp;
        }
        public T Add<T>(T x, T y)
        {
            dynamic x1 = x;
            dynamic y1 = y;

            return x1+ y1;
        }

        public void Calculate(in double radius, out double area, out double circumference)
        {
            area = 3.14 * radius * radius;
            circumference = 2 * 3.14 * radius;
        }
    }

    

}
