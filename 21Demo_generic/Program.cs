namespace _21Demo_generic
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Employee emp1 = new Employee();
            emp1.Id = 11;
            emp1.Name = "Hugh Jackman";
            emp1.Address = "NYC";

            Employee emp2 = new Employee();
            emp2.Id = 12;
            emp2.Name = "Hugh Grant";
            emp2.Address = "New Jersey";

            Employee emp3 = new Employee();
            emp3.Id = 13;
            emp3.Name = "Tom Ellise";
            emp3.Address = "London";

            Books book1 = new Books();
            book1.Author = "Amish";
            book1.Title = "Immortals of Meluha";

            #region Dictionary
            Books book2 = new Books();
            book2.Author = "Yashwant Kanetkar";
            book2.Title = "Let Us C++";

            //Dictionary<int ,Employee> dt = new Dictionary<int ,Employee>();
            //dt.Add(1, emp1);
            //dt.Add(2, emp2);
            //dt.Add(3, emp3);

            //foreach (var item in dt.Keys)
            //            {
            //    Console.WriteLine($"key : {item}");
            //    Employee e = dt[item];
            //    Console.WriteLine($"Value : {e.GetEmpDetails()}");
            //} 
            #endregion

            #region List<Book>
            //List<Books> allBooks = new List<Books>();
            //allBooks.Add(book1);
            //allBooks.Add(book2);

            //foreach (var book in allBooks)
            //            {
            //    book.GetBookDetails();
            //            } 
            #endregion
        }
    }

    public class Demo
    {
        public void show<T>(T obj)
        {
            Console.WriteLine($"Show : {obj}");
        }

        public R Display<P,Q,R,S>(P a,Q b, R c, S d)
        {
            Console.WriteLine($"{a}, {b}, {d}");
            return c;
        }

        public void Greet(String fnm, String lnm, String city = "Pune")
        {
            Console.WriteLine($"Hello ,{fnm} {lnm} from {city}...");
        }
    }

    public class Employee
    {
        private int _id;
        private String _name;
        private String _Address;

        public String Address
        {
            get { return _Address; }
            set { _Address = value; }
        }

        public String Name
        {
            get { return _name; }
            set { _name = value; }
        }

        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        public String GetEmpDetails()
        {
            return $" ID : {Id} , Name : {Name}, Address : {Address} ";
        }
    }

    public class Books
    {
        private string _BookTitle;
        private string _BookAuthor;

        public string Author
        {
            get { return _BookAuthor; }
            set { _BookAuthor = value; }
        }


        public string Title
        {
            get { return _BookTitle; }
            set { _BookTitle = value; }
        }
        public void GetBookDetails()
        {
            Console.WriteLine($"Author: {Author}, Book Title: {Title}");
        }
    }
}
