using Exam_System.Answers;
using Exam_System.Questions;

namespace Exam_System
{
    internal static class ExamBuilder
    {
        public static void Build(
            QuestionList questions)
        {
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("1- True Or False");
                Console.WriteLine("2- MCQ");
                Console.WriteLine("3- Multi Choice");
                Console.WriteLine("0- Finish Questions");

                int type =
                    int.Parse(Console.ReadLine());

                if (type == 0)
                    break;

                Console.Write("Question Body: ");
                string body =
                    Console.ReadLine();

                Console.Write("Marks: ");
                float marks =
                    float.Parse(Console.ReadLine());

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
                }
            }
        }
    }
}