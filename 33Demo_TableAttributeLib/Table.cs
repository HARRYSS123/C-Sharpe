namespace _33Demo_TableAttributeLib
{
    [AttributeUsage(AttributeTargets.Class)]
    public class TableAttribute : Attribute
    {
        private String _TableName;

        public String TableName
        {
            get { return _TableName; }
            set { _TableName = value; }
        }


    }

    [AttributeUsage(AttributeTargets.Property)]

    public class ColumnAttribute : Attribute
    {

        private String _ColumnName;
        private String _ColumnType;

      

        public String ColumnName
        {
            get { return _ColumnName; }
            set { _ColumnName = value; }
        }

        public String ColumnType
        {
            get { return _ColumnType; }
            set { _ColumnType = value; }
        }



    }
}
