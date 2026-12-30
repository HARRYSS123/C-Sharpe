
namespace _19Demo_Collection
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Employee Object
            Employee emp = new Employee();

            emp.id = 26;
            emp.name = "Harry";
            emp.Address = "Pune";

            // Display Employee Details
            emp.GetEmpDetails();


            // Book Object
            Books books = new Books();

            books.Author = "Harsh Shrish";
            books.BookTitle = "Love You Zindagi";

            // Display Book Details
            books.GetBookDetails();

            Console.ReadLine();
        }
    }

    public class Employee
    {
        private int _id;
        private string _name;
        private string _Address;

        public int id
        {
            get { return _id; }
            set { _id = value; }
        }

        public string name
        {
            get { return _name; }
            set { _name = value; }
        }

        public string Address
        {
            get { return _Address; }
            set { _Address = value; }
        }

        public void GetEmpDetails()
        {
            Console.WriteLine(
                $"ID : {id}, Name: {name}, Address : {Address}");
        }
    }

    public class Books
    {
        private string _BookTitle;
        private string _BookAuthor;

        public string Author
        {
            get { return _BookAuthor; }
            set { _BookAuthor = value; }
        }

        public string BookTitle
        {
            get { return _BookTitle; }
            set { _BookTitle = value; }
        }

        public void GetBookDetails()
        {
            Console.WriteLine(
                $"Author : {Author}, BookTitle : {BookTitle}");
        }
    }
}
