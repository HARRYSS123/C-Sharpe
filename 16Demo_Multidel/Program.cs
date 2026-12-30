namespace _16Demo_Multidel
{

    public delegate void MyHandler();
    internal class Program
    {
        static void Main(string[] args)
        {
            Exam e = new Exam();

            Console.WriteLine("Is Rules are Compalsary");

            bool isCompualsary = Convert.ToBoolean(Console.ReadLine());

            MyHandler obj1 = new MyHandler(e.BeforeTime);

            obj1 += new MyHandler(e.HallTicket);
            obj1 += e.HallNo;

            if (isCompualsary)
            {
                obj1 += e.Rules;
            }
            else
            {
                obj1 -= e.Rules;
            }

            obj1 += e.ExamComplete;

            obj1();
        }
    }

    public class Exam
    {

        public void BeforeTime()
        {
            Console.WriteLine("Arrive 15 min Before the exam .. ");
        }
        public void HallTicket()
        {
            Console.WriteLine("Received  Hall Ticket ...");
        }

        public void HallNo()
        {
            Console.WriteLine("What is Hall Ticket Number..");
        }

        public void Rules()
        {
            Console.WriteLine("No cheating is  allowed in the exam ");
        }

        public void ExamComplete()
        {
            Console.WriteLine("Exam Copleted ..");
        }

        
    }
}
