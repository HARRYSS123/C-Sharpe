namespace _09Demo_Property
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Computer com = new Computer();
            com.Id = 26;

            Console.WriteLine("Enter Name:");
            com.name = Console.ReadLine();

            Console.WriteLine($"ID :{com.Id}, Name: {com.name}");

            if(com.isActive)
            {
                for(int i=0;i<com.no.Length;i++)
                {
                    Console.WriteLine($"{com.no[i].ToString()}");
                }
            }
        }
    }

    public class Computer
    {
        private int _Id;
        private String _name;

        private bool _isActive = true;

        private int[] _no = { 10, 9, 8, 7, 6 };

        public int[] no
        {
            get
            {
                return _no;
            }
        }
        public bool isActive
        {
            get
            {
                return _isActive;
            }
        }

        public String name
        {
            set
            {
                if (value == "Harry")
                {
                    _name = value;
                }
                else
                {
                    Console.WriteLine("not Aceptable");
                }
            }
            get
            {
                return _name;
            }
        }

        public int Id
        {
            set
            {
                _Id = value;
            }
            get
            {
                return _Id;
            }
        }
       

    }
}
