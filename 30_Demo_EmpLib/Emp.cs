using _29Demo_CompanyAttributeLib;

namespace _30_Demo_EmpLib
{
    [Serializable]
    [Company(CompanyName ="BNY")]
    public class Emp
    {

        private int _id;
        private string _name;
        private string _Address;

        [Developer(DeveloperName = "Harry")]
        public int ID { 

            get { return _id; }
            set { _id = value; }

        }

        [Developer(DeveloperName = "Shemmdi")]
        public String Name { 

            get { return _name; }
            set { _name = value; }
        }

        [Developer(DeveloperName ="Soni Scam")]
        public String Address
        {
            get { return _Address; }
            set { _Address = value; }
        }

    }
}
