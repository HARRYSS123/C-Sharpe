namespace _07Demo_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter No :");
            int no = Convert.ToInt32(Console.ReadLine());
            Type noType = no.GetType();
            Console.WriteLine(noType.ToString());

            Console.WriteLine("Enter Double Salary :");
             double d = Convert.ToDouble(Console.ReadLine());
            Type salType = d.GetType();
            Console.WriteLine(salType.ToString());

            Console.WriteLine("ISActive : true/false");
            bool isActive = Convert.ToBoolean(Console.ReadLine());
            Type boolType = isActive.GetType();
            Console.WriteLine(boolType.ToString());

            String str = String.Format("No : {0}, Salary:{1}, isActive : {2}", no, d, isActive);
            Console.WriteLine(str);

            Console.WriteLine($"No : {no}, Salary : {d}, isActive : {isActive}");

        }
    }
}
