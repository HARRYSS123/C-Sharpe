
namespace _17Demo_Event
{
    public delegate void Mychecker(int check);

    internal class Program
    {
        static void Main(string[] args)
        {
            TicketChecker tc = new TicketChecker();

            // Subscribe methods to events
            tc._Checker += tc.Checker_Valid;
            tc._Unchecker += tc.UnChecker_Valid;

            Console.WriteLine("Enter Your Valid Checks Money..");

            tc.Checkers = Convert.ToInt32(Console.ReadLine());

            // Raise event based on amount
            tc.ValidPrice(tc.Checkers);

            // Call complaint method
            tc.Complain(tc.Checkers);
        }
    }

    public class TicketChecker
    {
        public event Mychecker _Checker;
        public event Mychecker _Unchecker;

        private int _Checkers;

        public int Checkers
        {
            set
            {
                _Checkers = value;
            }
            get
            {
                return _Checkers;
            }
        }

        public void ValidPrice(int checks)
        {
            if (checks > 500)
            {
                _Checker?.Invoke(checks);
            }
            else
            {
                _Unchecker?.Invoke(checks);
            }
        }

        public void Checker_Valid(int checks)
        {
            Console.WriteLine(
                $"Your Ticket Is Valid & Amount Paid Is {checks}");
        }

        public void UnChecker_Valid(int checks)
        {
            Console.WriteLine(
                $"You Are Not Valid To Go Forward. Amount Paid: {checks}");
        }

        public void Complain(int checks)
        {
            Console.WriteLine($"Complain Accepted : {checks}");
        }
    }
}
