using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace _24Demo_XMLSerilaizable
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Emp e = new Emp();
            e.Id = 26;
            e.Name = "Harry";
            e.Address = "Pune";

            //String filepath = @"D:\C#\24Demo_XMLSerilaizable\Data\empdata.xml";

            String filepath2 = @"D:\C#\24Demo_XMLSerilaizable\Data\empdata2.json";

            FileStream fs = null;

            #region SerilizableXML
            //    if (File.Exists(filepath))
            //    {
            //        fs = new FileStream(filepath, FileMode.Append, FileAccess.Write);
            //    }
            //    else
            //    {
            //        fs = new FileStream(filepath, FileMode.Create, FileAccess.Write);
            //    }

            //    Type type_obj = e.GetType();
            //    XmlSerializer xs = new XmlSerializer(type_obj);

            //    //XmlSerializer xs = new XmlSerializer(type_obj(Emp));

            //    xs.Serialize(fs, e);

            //    fs.Close();

            //    Console.WriteLine("Done....");
            //}
            #endregion



            #region DeserilizationXml
            //    if (File.Exists(filepath))
            //    {

            //        fs = new FileStream(filepath, FileMode.Open, FileAccess.Read);

            //        XmlSerializer xs = new XmlSerializer(typeof(Emp));

            //        Emp e1 = xs.Deserialize(fs) as Emp;

            //        fs.Close();

            //        Console.WriteLine($"{e1.Id}, {e1.Name}, {e1.Address}");
            //    }
            //    else
            //    {
            //        Console.WriteLine("File Does Not Exist..!!");
            //    }


            //}
            #endregion


            #region SerilizationJson
            //    if (File.Exists(filepath2))
            //    {
            //        fs = new FileStream(filepath2, FileMode.Append, FileAccess.Write);

            //    }
            //    else
            //    {
            //        fs = new FileStream(filepath2, FileMode.Create, FileAccess.Write);
            //    }

            //    JsonSerializer.Serialize<Emp>(fs, e);

            //    fs.Close();

            //    Console.WriteLine("Done..");
            //}
            #endregion

            #region DeSerilizationJson
            if (File.Exists(filepath2))
            {

                fs = new FileStream(filepath2, FileMode.Open, FileAccess.Read);


                Emp e1 = JsonSerializer.Deserialize<Emp>(fs);

                fs.Close();

                Console.WriteLine($"{e1.Id}, {e1.Name}, {e1.Address}");

            }
            else

            {
                Console.WriteLine("File Not Found...");
            }

        }
            #endregion
    }

    public class Emp
    {
        private int _Id;
        private string _Name;
        private string _Address;

        [JsonIgnore]
        public int Id
        {
            get { return _Id; }
            set { _Id = value; }
        }
        public string Name
        {
            get { return _Name; }
            set { _Name = value; }
        }

        //[XmlIgnore]
        public string Address
        {
            get { return _Address; }
            set { _Address = value; }
        }

    }
}
