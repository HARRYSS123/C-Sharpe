using _29Demo_CompanyAttributeLib;
using System.Reflection;

namespace _31Demo_CustomAttr
{
    internal class Program
    {
        static void Main(string[] args)
        {
            String path = @"D:\C#\30_Demo_EmpLib\bin\Debug\net10.0\30_Demo_EmpLib.dll";

            Assembly asm = Assembly.LoadFrom(path);
            Type[] types = asm.GetTypes();

            for (int i = 0; i < types.Length; i++)
            {
                        Type t = types[i];
                Attribute[] allAttribute = t.GetCustomAttributes().ToArray();

                for (int j = 0; j < allAttribute.Length; j++)
                {
                    Attribute attr = allAttribute[j];

                    if (attr is SerializableAttribute)
                    {
                        Console.WriteLine($"Type {t.FullName} is Serializable");
                    }
                    if (attr is CompanyAttribute)
                    {
                        CompanyAttribute c = attr as CompanyAttribute;
                        Console.WriteLine($"This type : {t.FullName} is developed & belongs to {c.CompanyName}");
                    }
                    
                }

                PropertyInfo[] allProperties = t.GetProperties();

                for (int j = 0; j < allProperties.Length; j++)
                {
                    PropertyInfo prop = allProperties[j];

                    Attribute[] attr2 = prop.GetCustomAttributes().ToArray();

                    for (int k = 0; k < attr2.Length; k++)
                    {
                        Attribute a = attr2[k];

                        if(a is DeveloperAttribute)
                        {
                            DeveloperAttribute d = a as DeveloperAttribute;
                            Console.WriteLine($"Developer Name : {d.DeveloperName}");
                        }
                    }
                }
            }
        }
    }
}
