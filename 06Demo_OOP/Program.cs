namespace _06Demo_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("Enter Your Choice : 1.PDF, 2.DOCX, 3.Excel, 4.JSON, 5.CSV");
                int ch = Convert.ToInt32(Console.ReadLine());


                ReportFactory factory = new ReportFactory();
                Report someReport = factory.GetSomeReportObj(ch);

                someReport.GenerateMethod();

                Console.WriteLine("Do you want to continue ? Y/N");
                String ch1 = Console.ReadLine().ToString();

                if(ch1 == "n")
                {
                    break;
                }
            }
        }
    }

    public abstract class Report
    {
        protected abstract void parse();
        protected abstract void validate();

        protected abstract void save();

        public virtual void GenerateMethod()
        {
            parse();
            validate();
            save();
        }
    }

    public abstract class Specialreport : Report
    {
        protected abstract void Revalidate();

        public sealed override void GenerateMethod()
        {
            parse();
            validate();
            Revalidate();
            save();
        }

    }

    public class ReportFactory
    {
        public Report GetSomeReportObj(int ch)
        {
            Report someReport = null;

            switch (ch)
            {
                case 1:
                    someReport = new PDF();
                    break;
                case 2:
                    someReport = new DOCX();
                    break;
                case 3: 
                    someReport = new Excel();
                    break;
                case 4:
                    someReport = new JSON();
                    break;
                case 5:
                    someReport = new CSV();
                    break;
                default:
                    Console.WriteLine("Inavlid report ..");
                    break;

            }
            return someReport;
        }
    }

    public class PDF : Report
    {
        protected override void parse()
        {
            Console.WriteLine("PDF Parsed !");
        }

        protected override void save()
        {
            Console.WriteLine("PDF Saved..");
        }

        protected override void validate()
        {
            Console.WriteLine("PDF Validated..");
        }
    }

    public class DOCX : Report
    {
        protected override void parse()
        {
            Console.WriteLine("DOCX paresd");
        }

        protected override void save()
        {
            Console.WriteLine("DOCX Saved");
        }

        protected override void validate()
        {
            Console.WriteLine("DOCX Validated..");
        }
    }

    public class Excel : Report
    {
        protected override void parse()
        {
            Console.WriteLine("Excel parsed");
        }

        protected override void save()
        {
            Console.WriteLine("Excel saved..");
        }

        protected override void validate()
        {
            Console.WriteLine("Excel validated..");
        }
    }

    public class JSON : Specialreport
    {
        protected override void parse()
        {
            Console.WriteLine("JSON Parsed..");
        }

        protected override void Revalidate()
        {
            Console.WriteLine("JSON Revalidated..");
        }

        protected override void save()
        {
            Console.WriteLine("JSON saved..");
        }

        protected override void validate()
        {
            Console.WriteLine("JSON validated..");
        }
    }

    public class CSV : Specialreport
    {
        protected override void parse()
        {
            Console.WriteLine("CSV Parsed..");
        }

        protected override void Revalidate()
        {
            Console.WriteLine("CSV Revalidated..");
        }

        protected override void save()
        {
            Console.WriteLine("CSV saved..");
        }

        protected override void validate()
        {
            Console.WriteLine("CSV validated..");
        }
    }

}
