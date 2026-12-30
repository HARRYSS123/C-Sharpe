namespace _22Demo_FileIO
{
    internal class Program
    {
        static void Main(string[] args)
        {
            FileStream fs = null;

            MyFriends fri = new MyFriends();

            #region WritingFile

            //fri.Id = 26;
            //fri.Name = "Harish Saraf";
            //fri.City = "Pune";

            if (File.Exists(@"D:\C#\22Demo_FileIO\Data\data2.txt"))
            {
                fs = new FileStream(
                    @"D:\C#\22Demo_FileIO\Data\data2.txt",
                    FileMode.Append,
                    FileAccess.Write);
            }
            else
            {
                fs = new FileStream(
                    @"D:\C#\22Demo_FileIO\Data\data2.txt",
                    FileMode.Create,
                    FileAccess.Write);
            }

            StreamWriter sw = new StreamWriter(fs);

            sw.WriteLine("MKC ...");
            sw.WriteLine("Sorry...");

            //sw.WriteLine(fri.Id);
            //sw.WriteLine(fri.Name);
            //sw.WriteLine(fri.City);

            sw.Flush();

            sw.Close();
            fs.Close();

            Console.WriteLine("Done ...");

            #endregion



            #region ReaderFile
            //if (File.Exists(filepath))
            //{

            //    fs = new FileStream(filepath, FileMode.Open, FileAccess.Read);
            //    sr = new StreamReader(fs);

            //    string data;

            //    while ((data = sr.ReadLine()) != null)
            //    {
            //        Console.WriteLine(data);
            //    }

            //    sr.Close();
            //    fs.Close();
            //    //Console.WriteLine(data);
            //}
            //else
            //{
            //    Console.WriteLine("File Not Find ...");
            //} 
            #endregion




        

        public class MyFriends
        {
            private int _Id;
            private String _Name;
            private String _City;


            public String City
            {
                get { return _City; }
                set { _City = value; }
            }
            public String Name
            {
                get { return _Name; }
                set { _Name = value; }
            }
            public int Id
            {
                get { return _Id; }
                set { _Id = value; }
            }
        }
    }
