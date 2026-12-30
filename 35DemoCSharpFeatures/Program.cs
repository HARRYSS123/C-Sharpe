namespace _35DemoCSharpFeatures
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Partial
            //Partial Class
            //Cmath cm = new Cmath();
            //cm.Add(10, 20);
            //cm.Sub(50, 30); 
            #endregion

            #region Object Initializer
            //Object Initializer
            //MyFriends mf = new MyFriends()
            //{ City = "Mumbai" };
            //Console.WriteLine(mf.City);

            //MyFriends mf1 = new MyFriends()
            //{ City = "Pune", ID = 26 };
            //Console.WriteLine($"{mf1.ID} {mf1.City}");

            //MyFriends mf2 = new MyFriends()
            //{ City = "Banglore", ID= 26 , Name ="VK"};
            //Console.WriteLine($"{mf2.ID} {mf2.Name} {mf2.City}"); 
            #endregion

            #region UserInput
            //Console.WriteLine("Enter Your Id :");
            //int id1 = Convert.ToInt32(Console.ReadLine());

            //Console.WriteLine("Enter Your Name :");
            //String nm = Console.ReadLine();

            //Console.WriteLine("Enter Your City :");
            //String c = Console.ReadLine();

            //MyFriends m = new MyFriends() { ID = id1 ,Name= nm, City = c };

            //Console.WriteLine($"{m.ID} {m.Name} {m.City}"); 
            #endregion

            #region Collection Framework
            //List<MyFriends> list = new List<MyFriends>()
            //{
            //    new MyFriends{ID = 91,Name= "Shemdi",City="Mumbai"},
            //    new MyFriends{ID = 85,Name= "Welcome Bhai",City="Chhattisgarh"},
            //    new MyFriends{ID = 06,Name= "Soni Scam",City="Bhopal"},
            //    new MyFriends{ID = 54,Name= "Topper",City="Bihar"},
            //    new MyFriends{ID = 86,Name= "Sneha",City="Haryana"},
            //};

            //foreach (MyFriends myfri in list)
            //{
            //    Console.WriteLine($"{myfri.ID} {myfri.Name} {myfri.City}");

            //} 
            #endregion

            #region Auto-properties

            //Emp e = new Emp() { id = 1, Name = "harry", City = "pune" };
            //Console.WriteLine(e.GetEmpDetails()); 
            #endregion



        }
    }

    public class MyFriends
    {
        private int _id;
        private string _name;
        private string _city;

        

        public int ID
        {
            get { return _id; }
            set { _id = value; }
        }

        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }

        public String City
        {
            get { return _city; }
            set { _city = value; }
        }

    }


    //Auto-Properties
    public class Emp
    {
        public int id { set; get; }
        public String Name { set; get; }
        public String City { set;get;  }

        public String GetEmpDetails()
        {
            return $"Id :{id} , Name : {Name} , City :{City}";
        }
    }

    
}
