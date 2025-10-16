// See https://aka.ms/new-console-template for more information
namespace Student_MarkSheet
{
    class Program
    {
        public const string Exc = "Excelent";
        public const string vg = "Weldone for your Improvement";
        public const string g = "Keep Working";
        public const string p = "Nedds Improvement";
        public const string f = "bring your parents tomorrow";
        static void Main(string[] args)
        {
            Console.WriteLine("please  enter student name:");
            string name = Console.ReadLine();
            Console.WriteLine("please  enter student rollNo.:");
            string rollno = Console.ReadLine();
            Console.WriteLine("please  enter Student Class  name");
            string standards = Console.ReadLine();
            Console.WriteLine("please  enter student urdu marks:");
            int u = int.Parse(Console.ReadLine());
             Console.WriteLine("please  enter student English marks:");
            int e = int.Parse(Console.ReadLine());
            Console.WriteLine("please  enter student Computer marks:");
            int c = int.Parse(Console.ReadLine());
             Console.WriteLine("please  enter student Biology marks:");
            int b = int.Parse(Console.ReadLine());
             Console.WriteLine("please  enter student Maths marks:");
            int m = int.Parse(Console.ReadLine());

            int obtMarks = u + e + c + b + m;
            double marksPercentage = obtMarks * 100 / 500;
            Console.WriteLine("Student Obtsined Marks Is {0} ::", obtMarks);
            Console.WriteLine("Student  Marks Percentage Is {0} ::", marksPercentage);
            Console.WriteLine("<<<<<<<<<<<Your's Grade Is>>>>>>>>>>>>>>>");
            if (marksPercentage >= 90)
            {
                Console.WriteLine("Grade A+");
                Console.WriteLine(Exc);
            }
            else if (marksPercentage >= 80)
            {
                Console.WriteLine("Grade B");
                Console.WriteLine(vg);
            }
            else if (marksPercentage >= 70)
            {
                Console.WriteLine("Grade c");
                Console.WriteLine(g);
            }
            else if (marksPercentage >= 60)
            {
                Console.WriteLine("Grade d");
                Console.WriteLine(p);
            }
            else if (marksPercentage >= 50)
            {
                Console.WriteLine("Grade: f+");
                Console.WriteLine(p);
            }
            else
            {
                Console.WriteLine("Yoc got a Supply ");
                Console.WriteLine(f);
            }
            
            if (u < 33)
            {
                 Console.WriteLine("Yoc got a Supply in Urdu ");
            }if (e < 33)
            {
                 Console.WriteLine("Yoc got a Supply in English ");
            }if (c < 33)
            {
                 Console.WriteLine("Yoc got a Supply in Computer ");
            }if (b < 33)
            {
                 Console.WriteLine("Yoc got a Supply in Biology ");
            }if (m < 33)
            {
                 Console.WriteLine("Yoc got a Supply in Maths ");
            }

            Console.ReadLine();
        }
    }
}