using _33Demo_TableAttributeLib;
using System.Reflection;
namespace _34Demo_MyORM
{
    internal class Program
    {
        static void Main(string[] args)
        {
            String path = @"D:\C#\32Demo_EmployeeLib\bin\Debug\net10.0\32Demo_EmployeeLib.dll";

            Assembly asm = Assembly.LoadFrom(path);

            Type[] allTypes = asm.GetTypes();

            for (int i = 0; i < allTypes.Length; i++)
            {
                Type t = allTypes[i];

                String query = "Create table";

                Attribute[] allAttribute = t.GetCustomAttributes().ToArray();

                for (int j = 0; j < allAttribute.Length; j++)
                {
                    Attribute attr = allAttribute[j];

                    if (attr is TableAttribute)
                    {
                        TableAttribute t1 = attr as TableAttribute;

                        query = query + t1.TableName + "(";
                    }
                }

                PropertyInfo[] allProperties = t.GetProperties();

                for (int j = 0; j < allProperties.Length; j++)
                {
                    PropertyInfo prop = allProperties[j];

                    Attribute[] propAttribute = prop.GetCustomAttributes().ToArray();

                    for (int k = 0; k < propAttribute.Length; k++)
                    {
                        Attribute pattr = propAttribute[k];

                        if(pattr is ColumnAttribute )
                        {
                            ColumnAttribute c = pattr as ColumnAttribute;

                            query = query + c.ColumnName + " " + c.ColumnType + ",";
                        }
                    }
                }

                query = query.TrimEnd(',') + ")";

                Console.WriteLine(query);

                String Filepath = @"D:\C#\34Demo_MyORM\SQLQueries\sqlquery1.sql";

                File.WriteAllText(Filepath, query);

                Console.WriteLine("Done");

            }
        }
    }
}
