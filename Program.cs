using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

class Student
{
    public string Name { get; private set; }
    public List<double> QuizScores { get; private set; }
    public List<double> ExamScores { get; private set; }
    public List<double> ProjectScores { get; private set; }

    private const double QuizWeight = 0.30;
    private const double ExamWeight = 0.50;
    private const double ProjectWeight = 0.20;

    public Student(string name, List<double> quizScores, List<double> examScores, List<double> projectScores)
    {
        Name = name;
        QuizScores = quizScores;
        ExamScores = examScores;
        ProjectScores = projectScores;
    }

    public double FinalGrade()
    {
        double quizAverage = QuizScores.Average();
        double examAverage = ExamScores.Average();
        double projectAverage = ProjectScores.Average();

        return (quizAverage * QuizWeight) + (examAverage * ExamWeight) + (projectAverage * ProjectWeight);
    }

    public string GetLetterGrade()
    {
        double finalGrade = FinalGrade();
        if (finalGrade >= 90) return "A";
        else if (finalGrade >= 80) return "B";
        else if (finalGrade >= 70) return "C";
        else if (finalGrade >= 60) return "D";
        else return "F";
    }
}



namespace _1__Student_Grade_Ledger__Weighted_
{

    class Program
    {
        static void Main(string[] args)
        {
            List<Student> students = new List<Student>();
            Console.Write("Enter the number of students: ");
            int numberOfStudents = int.Parse(Console.ReadLine());

            for (int i = 0; i < numberOfStudents; i++)
            {
                Console.Write($"Enter name for student {i + 1}: ");
                string name = Console.ReadLine();

                List<double> quizScores = GetScores("quizzes");
                List<double> examScores = GetScores("exams");
                List<double> projectScores = GetScores("projects");

                students.Add(new Student(name, quizScores, examScores, projectScores));
            }

        }

        static List<double> GetScores(string type)
        {
            List<double> scores = new List<double>();
            Console.Write($"Enter the number of {type} scores: ");
            int count = int.Parse(Console.ReadLine());

            for (int i = 0; i < count; i++)
            {
                double score;
                while (true)
                {
                    Console.Write($"Enter score {i + 1} for {type}: ");
                    string input = Console.ReadLine();
                    if (double.TryParse(input, out score) && score >= 0 && score <= 100)
                    {
                        scores.Add(score);
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Invalid score. Please enter a number between 0 and 100.");
                    }
                }
            }
            return scores;
        }
        static void DisplayTopStudents(List<Student> students)
        {
            var topStudents = students.OrderByDescending(s => s.FinalGrade()).Take(3);
            Console.WriteLine("\nTop 3 Students:");
            foreach (var student in topStudents)
            {
                Console.WriteLine($"{student.Name}: {student.FinalGrade():F2} - {student.GetLetterGrade()}");
            }
        }
        private void DisplayFailingStudents(List<Student> students)
        {
            var failingStudents = students.Where(s => s.FinalGrade() < 60);
            Console.WriteLine("\nFailing Students:");
            foreach (var student in failingStudents)
            {
                Console.WriteLine($"{student.Name}: {student.FinalGrade():F2} - {student.GetLetterGrade()}");
            }
        }
    }
}





