namespace _08Demo_Logger
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("Enter Your Database choices : 1.MySql, 2.Oracle");
                int dbch = Convert.ToInt32(Console.ReadLine());

                DatabaeFactory factory = new DatabaeFactory();
                Database somedbobj = factory.GetsomeDataBase(dbch);

                Console.WriteLine("Enter choices of db op : 1.insert , 2.update , 3.delete ");
                int opch = Convert.ToInt32(Console.ReadLine());

                switch (opch) {

                    case 1:
                        somedbobj.Insert();
                        break;

                    case 2:
                        somedbobj.Update();
                        break;

                    case 3:
                        somedbobj.Delete();
                        break;
                    default:
                        Console.WriteLine("Invlaid Choice..");
                        break;
                }

                Console.WriteLine("Enter do you want to continue ? Y/N");
                String ynch = Console.ReadLine().ToLower();

                if(ynch == "n")
                {
                    break;
                }
            }
        }
    }

    public abstract class Database
    {
        protected abstract void DoInsert();
        protected abstract void DoUpdate();
        protected abstract void DoDelete();
        protected abstract String GetDatabaseName();

        public Logger _logger = null;

        protected Database()
                {
                    _logger = Logger.GetLogger();

                }
        
        public void Insert()
        {
            DoInsert();
            _logger.Log($"insert op done {GetDatabaseName()}");
        }

        public void Update()
        {
            DoUpdate();
            _logger.Log($"Update op done {GetDatabaseName()}");
        }

        public void Delete() 
        {
            DoDelete();
            _logger.Log($"Delete op done {GetDatabaseName()}");
        }
    }

    public class DatabaeFactory
    {
        public Database GetsomeDataBase(int op)
        {
            Database obj = null;
            switch (op)
            {
                case 1:
                    obj = new MySqlServer();
                    break;
                case 2:
                    obj = new OracleServer();
                    break;
                default:
                    Console.WriteLine("Invalid choice");
                    break;
            }
            return obj;
        }
    }

    public class MySqlServer : Database
    {
        protected override String GetDatabaseName()
        {
            return "MySql Server";
        }

        protected override void DoInsert()
        {
            Console.WriteLine("insert op done in  my sql");
        }
        protected override void DoUpdate()
        {
            Console.WriteLine("Update op done in my sql");
        }

        protected override void DoDelete()
        {
            Console.WriteLine("Delete op done in my sql");
        }

        
    }

    public class OracleServer : Database
    {
        protected override String GetDatabaseName()
        {
            return "Oracle Server";
        }

        protected override void DoInsert()
        {
            Console.WriteLine("insert op done in oracle ");
        }

        protected override void DoUpdate()
        {
            Console.WriteLine("update op done in oracle");
        }

        protected override void DoDelete()
        {
            Console.WriteLine("delete op done in oracle");
        }
    }

    public class Logger
    {
        private static Logger _logger = new Logger();

        private Logger()
        {
            Console.WriteLine("Logger obj is created..");
        }

        public static Logger GetLogger()
        {
            return _logger;
        }

        public void Log(String meassage)
        {
            Console.WriteLine($"Logged - {meassage} at {DateTime.Now.ToString()}");
        }
    }

}
