using Exam_System.Answers;
using System.Linq;

namespace Exam_System.Questions
{
    internal class MChoices : Question
    {
        public int[] CorrectChoices { get; set; }

        public MChoices(
            string body,
            float marks,
            AnswerList answers,
            int[] correctChoices)
            : base("Multi Choice", body, marks)
        {
            if (answers.Count < 2)
                throw new ArgumentException("At least 2 answers required.");

            if (answers.Count > 4)
                throw new ArgumentException("Maximum 4 answers.");

            Answers = answers;
            CorrectChoices = correctChoices;
        }

        public override bool Equals(object? obj)
        {
            if (obj is int[] userChoices)
            {
                int[] correct =
                    (int[])CorrectChoices.Clone();

                int[] user =
                    (int[])userChoices.Clone();

                Array.Sort(correct);
                Array.Sort(user);

                return correct.SequenceEqual(user);
            }

            return false;
        }

        public override int GetHashCode()
        {
            return CorrectChoices.Length;
        }
    }
}