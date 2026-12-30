using System.Runtime.Serialization.Formatters.Binary;

namespace _22Demo_FileINOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
           // String filepath = @"D:\C#\22Demo_FileINOP\Data\data.txt";
            String filepath2 = @"D:\C#\22Demo_FileINOP\Data\Data2.txt";
            FileStream fs = null;

            MyFriends fri = new MyFriends();

            #region Writer

            fri.id = 91;
            fri.name = "tejaa";
            fri.city = "Mumbai";

            if (File.Exists(filepath2))
            {

                fs = new FileStream(filepath2, FileMode.Append, FileAccess.Write);
            }
            else
            {
                fs = new FileStream(filepath2, FileMode.Create, FileAccess.Write);
            }

            //StreamWriter sr = new StreamWriter(fs);

            BinaryFormatter bf = new BinaryFormatter();
            bf.Serialize(fs, fri);

            //sr.WriteLine("Shemmdi...");
            //sr.WriteLine("aahes..");
            //sr.WriteLine("Tu..");

            //sr.Write(fri);

            //sr.Flush();
            //sr.Close();
            fs.Close();

            Console.WriteLine("Done..");
        }
            #endregion

        #region Reader

        //    if (File.Exists(filepath))
        //    {
        //        fs = new FileStream(filepath, FileMode.Open, FileAccess.Read);
        //    }
        //    else
        //    {
        //        Console.WriteLine("File Not Found..");
        //    }

        //    StreamReader sr = new StreamReader(fs);
        //    String data = sr.ReadToEnd();

        //    sr.Close();
        //    fs.Close();

        //    Console.WriteLine(data);
        //} 
        #endregion

        public class MyFriends
        {
            private int _id;
            private String _name;
            private String _city;

            public String city
            {
                get { return _city; }
                set { _city = value; }
            }

            public String name
            {
                get { return _name; }
                set { _name = value; }
            }
            public int id
            {
                get { return _id; }
                set { _id = value; }
            }

            public override string ToString()
            {
                return $"ID : {id} ,Name : {name} , City : {city} ";
            }

        }
    }
}