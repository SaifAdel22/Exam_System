using Exam_System.Exam;
using Exam_System.Files;

namespace Exam_System
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine(
                Directory.GetCurrentDirectory());

            QuestionList questions =
                new QuestionList("Exam.txt");


            Exam.Exam exam =
                ExamFactory.CreateExam(
                    questions);


            Student s1 =
                new Student("Saif");

            Student s2 =
                new Student("Ahmed");


            exam.ExamStarted += s1.Notify;
            exam.ExamStarted += s2.Notify;
            exam.Start();


            ExamBuilder.Build(
                questions);


            ExamFile.CreateTeacherFile(
                exam);

            ExamFile.CreateStudentFile(
                exam);


            exam.Start();

            Console.Clear();
            Console.WriteLine();
            Console.WriteLine("Choose Mode:");
            Console.WriteLine("1- Student Mode");
            Console.WriteLine("2- Correct From File");

            int mode =
                int.Parse(Console.ReadLine());


            if (mode == 1)
            {
                float score =
                    exam.StartExam();

                Console.WriteLine();
               
            }

            else if (mode == 2)
            {
                Console.Write(
                    "Enter Student Answers File Path: ");

                string filePath =
                    Console.ReadLine();

                float score =
                    exam.CorrectFromFile(
                        filePath);

                Console.WriteLine();

            }

            else
            {
                Console.WriteLine(
                    "Invalid Mode");
            }


            exam.Finish();

            Console.WriteLine();
            Console.WriteLine(
                $"Exam Status: {exam.Mode}");
        }
    }
}