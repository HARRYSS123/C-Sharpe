using _33Demo_TableAttributeLib;
using System.ComponentModel.DataAnnotations;



namespace _32Demo_EmployeeLib
{
    [Table(TableName = "Emp")]
    public class Emp
    {
        private int _id;
        private string _name;
        private String _Address;


        [Column(ColumnName ="EID", ColumnType = "int")]
        public int ID 
        {
            get {  return _id; }
            set { _id = value; }
        }

        [Column(ColumnName = "EName", ColumnType = "varchar(50)")]
        public String Name
        {
            get { return _name; }
            set { _name = value; }
        }

        [Column(ColumnName = "EAddress", ColumnType = "varchar(50)")]
        public String Address
        {
            get { return _Address; }
            set { _Address = value; }
        }
    }
}
