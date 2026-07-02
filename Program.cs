using Exam_System.Answers;
using Exam_System.Questions;

namespace Exam_System
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine(Directory.GetCurrentDirectory());
            QuestionList questions =
                new QuestionList("Exam.txt");

            while (true)
            {
                Console.WriteLine("\n===== Teacher Mode =====");
                Console.WriteLine("1- True Or False");
                Console.WriteLine("2- MCQ");
                Console.WriteLine("3- Multi Choice");
                Console.WriteLine("0- Start Exam");

                int type = int.Parse(Console.ReadLine());

                if (type == 0)
                    break;

                Console.Write("Question Body: ");
                string body = Console.ReadLine();

                Console.Write("Marks: ");
                float marks = float.Parse(Console.ReadLine());

                switch (type)
                {
                    case 1:
                        {
                            Console.WriteLine(
                                "Correct Answer (1=True, 2=False)");

                            int correct =
                                int.Parse(Console.ReadLine());

                            questions.Add(
                                new TrueOrFalse(
                                    body,
                                    marks,
                                    correct));

                            break;
                        }

                    case 2:
                        {
                            AnswerList answers =
                                new AnswerList();

                            Console.WriteLine(
                                "Enter 4 choices:");

                            for (int i = 0; i < 4; i++)
                            {
                                Console.Write(
                                    $"Choice {i + 1}: ");

                                answers.Add(
                                    new Answer(
                                        i + 1,
                                        Console.ReadLine()));
                            }

                            Console.Write(
                                "Correct Choice Number: ");

                            int correct =
                                int.Parse(Console.ReadLine());

                            questions.Add(
                                new MCQ(
                                    body,
                                    marks,
                                    answers,
                                    answers[correct - 1]));

                            break;
                        }

                    case 3:
                        {
                            AnswerList answers =
                                new AnswerList();

                            Console.WriteLine(
                                "Enter 4 choices:");

                            for (int i = 0; i < 4; i++)
                            {
                                Console.Write(
                                    $"Choice {i + 1}: ");

                                answers.Add(
                                    new Answer(
                                        i + 1,
                                        Console.ReadLine()));
                            }

                            Console.WriteLine(
                                "Correct choices separated by space:");

                            int[] correctChoices =
                                Console.ReadLine()
                                .Split(' ')
                                .Select(int.Parse)
                                .ToArray();

                            questions.Add(
                                new MChoices(
                                    body,
                                    marks,
                                    answers,
                                    correctChoices));

                            break;
                        }

                    default:
                        Console.WriteLine(
                            "Invalid Choice");
                        break;
                }
            }

            Console.Clear();

            Console.WriteLine(
                "===== Student Mode =====");

            float score = 0;
            float totalMarks = 0;

            foreach (Question q in questions)
            {
                totalMarks += q.Marks;

                Console.WriteLine();
                Console.WriteLine(q);

                if (q is TrueOrFalse tf)
                {
                    Console.Write(
                        "Your Answer: ");

                    int answer =
                        int.Parse(Console.ReadLine());

                    if (tf.Equals(answer))
                        score += tf.Marks;
                }

                else if (q is MCQ mcq)
                {
                    Console.Write(
                        "Your Answer: ");

                    int answer =
                        int.Parse(Console.ReadLine());

                    if (mcq.Equals(answer))
                        score += mcq.Marks;
                }

                else if (q is MChoices multi)
                {
                    Console.WriteLine(
                        "Enter answers separated by space:");

                    int[] answers =
                        Console.ReadLine()
                        .Split(' ')
                        .Select(int.Parse)
                        .ToArray();

                    if (multi.Equals(answers))
                        score += multi.Marks;
                }
            }

            Console.WriteLine();
            Console.WriteLine("===== Result =====");
            Console.WriteLine(
                $"Score = {score}/{totalMarks}");
        }
    }
}