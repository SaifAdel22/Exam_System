using Exam_System.Questions;

namespace Exam_System.Files
{
    internal class ExamFile
    {
        public static void CreateStudentFile(Exam.Exam exam)
        {
            string path =
                Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "StudentExam.txt");

            using StreamWriter sw =
                new StreamWriter(path);

            sw.WriteLine($"Subject: {exam.Subject.Name}");
            sw.WriteLine($"Time: {exam.Duration}");
            sw.WriteLine();

            int counter = 1;

            foreach (Question q in exam.Questions)
            {
                sw.WriteLine($"Q{counter})");
                sw.WriteLine(q);
                sw.WriteLine("Answer: __________");
                sw.WriteLine();

                counter++;
            }

            Console.WriteLine($"Student File => {path}");
        }

        public static void CreateTeacherFile(Exam.Exam exam)
        {
            string path =
                Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "TeacherExam.txt");

            using StreamWriter sw =
                new StreamWriter(path);

            sw.WriteLine($"Subject: {exam.Subject.Name}");
            sw.WriteLine($"Time: {exam.Duration}");
            sw.WriteLine();

            int counter = 1;

            foreach (Question q in exam.Questions)
            {
                sw.WriteLine($"Q{counter})");
                sw.WriteLine(q);

                if (q is TrueOrFalse tf)
                    sw.WriteLine($"Correct Answer: {tf.CorrectAnswer.Id}");

                else if (q is MCQ mcq)
                    sw.WriteLine($"Correct Answer: {mcq.CorrectAnswer.Id}");

                else if (q is MChoices multi)
                    sw.WriteLine(
                        $"Correct Answer: {string.Join(" ", multi.CorrectChoices)}");

                sw.WriteLine();

                counter++;
            }

            Console.WriteLine($"Teacher File => {path}");
        }
    }
}