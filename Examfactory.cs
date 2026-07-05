using Exam_System.Subjects;

namespace Exam_System.Exam
{
    internal static class ExamFactory
    {
        public static Exam CreateExam(QuestionList questions)
        {
            Console.Write("Enter Subject Id: ");
            int subjectId = int.Parse(Console.ReadLine());

            Console.Write("Enter Subject Name: ");
            string subjectName = Console.ReadLine();

            Subject subject =
                new Subject(subjectId, subjectName);

            Console.Write("Enter Exam Time (minutes): ");
            TimeSpan time =
                TimeSpan.FromMinutes(
                    int.Parse(Console.ReadLine()));

            Console.WriteLine("Choose Exam Type:");
            Console.WriteLine("1- Practice Exam");
            Console.WriteLine("2- Final Exam");

            int examType =
                int.Parse(Console.ReadLine());

            if (examType == 1)
            {
                return new PracticeExam(
                    time,
                    subject,
                    questions);
            }

            return new FinalExam(
                time,
                subject,
                questions);
        }
    }
}