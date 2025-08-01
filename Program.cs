using System;

    namespace mssa_challenge4
{
    internal class Program
    {
        public class Student
        {
            public int RollNo { get; set; } 
            public string Name { get; set; }
            public int Physics { get; set; }
            public int Chemistry { get; set; }
            public int ComputerApplication { get; set; }

            public int TotalMarks => Physics + Chemistry + ComputerApplication;
            public double Percentage => TotalMarks / 3.0;

            public string Division
            {
                get
                {
                    if (Percentage >= 60)
                        return "First";
                    else if (Percentage >= 45)
                        return "Second";
                    else if (Percentage >= 35)
                        return "Third";
                    else
                        return "Fail";
                }
            }
        }

        static void Main(string[] args)
        {
            Console.Write("Input the Roll Number of the student: ");
            int rollNo = int.Parse(Console.ReadLine() ?? "0");

            Console.Write("Input the Name of the Student: ");
            string name = Console.ReadLine() ?? "";

            Console.Write("Input the marks of Physics, Chemistry and Computer Application: ");
            string[] marksInput = (Console.ReadLine() ?? "").Split(' ');
            int physics = int.Parse(marksInput[0]);
            int chemistry = int.Parse(marksInput[1]);
            int computerApp = int.Parse(marksInput[2]);

            Student student = new Student
            {
                RollNo = rollNo,
                Name = name,
                Physics = physics,
                Chemistry = chemistry,
                ComputerApplication = computerApp
            };

            Console.WriteLine("\nRoll No : {0}", student.RollNo);
            Console.WriteLine("Name of Student : {0}", student.Name);
            Console.WriteLine("Marks in Physics : {0}", student.Physics);
            Console.WriteLine("Marks in Chemistry : {0}", student.Chemistry);
            Console.WriteLine("Marks in Computer Application : {0}", student.ComputerApplication);
            Console.WriteLine("Total Marks = {0}", student.TotalMarks);
            Console.WriteLine("Percentage = {0:F2}", student.Percentage);
            Console.WriteLine("Division = {0}", student.Division);
        }
    }
}
