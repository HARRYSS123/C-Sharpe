namespace _29Demo_CompanyAttrLib
{
    internal class Comapany
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }

    [AttributeUsage(AttributeTargets.Class)]
    public class CompanyAttribute :Attribute
    {
        private String _CompanyName;

        //private String CompanyName;

        public String CompanyName
        {
            get { return _CompanyName; }
            set { _CompanyName = value; }
        }

    }

    [AttributeUsage(AttributeTargets.Property)]
    public class DeveloperAttribute : Attribute
    {
        private String _DeveloperName;

        

        public String DeveloperName
        {
            get { return _DeveloperName; }
            set { _DeveloperName = value; }
        }

    }
}
