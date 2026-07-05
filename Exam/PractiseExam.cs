using Exam_System.Questions;
using Exam_System.Subjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace Exam_System.Exam
{
    
        class PracticeExam : Exam
        {
            public PracticeExam(
                TimeSpan duration,
                Subject subject,
                QuestionList questions)
                : base(duration, subject, questions)
            {
            }

            public override void ShowExam()
            {
                foreach (Question q in Questions)
                {
                    Console.WriteLine(q);

                    Console.Write("Answer: ");

                    string ans =
                        Console.ReadLine();

                    Console.WriteLine(
                        "Correct Answer:");

                    if (q is TrueOrFalse tf)
                        Console.WriteLine(
                            tf.CorrectAnswer);

                    else if (q is MCQ mcq)
                        Console.WriteLine(
                            mcq.CorrectAnswer);

                    Console.WriteLine();
                }
            }
        public override float StartExam()
        {
            float score = 0;
            float totalMarks = 0;

            foreach (Question q in Questions)
            {
                totalMarks += q.Marks;
                Console.WriteLine(q);

                if (q is TrueOrFalse tf)
                {
                    int answer = int.Parse(Console.ReadLine());

                    if (tf.Equals(answer))
                        score += tf.Marks;

                    Console.WriteLine(
                        $"Correct Answer: {tf.CorrectAnswer}");
                }

                else if (q is MCQ mcq)
                {
                    int answer = int.Parse(Console.ReadLine());

                    if (mcq.Equals(answer))
                        score += mcq.Marks;

                    Console.WriteLine(
                        $"Correct Answer: {mcq.CorrectAnswer}");
                }

                else if(q is MChoices multi)
                {
                    int[] answers =
                        Console.ReadLine()
                        .Split(' ')
                        .Select(int.Parse)
                        .ToArray();
                    if (multi.Equals(answers))
                        score += multi.Marks;
                    Console.WriteLine(
                        $"Correct Answers: {string.Join(" ", multi.CorrectChoices)}");
                }
                Console.WriteLine();
            }
            Console.WriteLine($"Your score: {score}/{totalMarks}");
            return score;
        }
    }
    
}
