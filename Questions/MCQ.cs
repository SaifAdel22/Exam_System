using Exam_System.Answers;

namespace Exam_System.Questions
{
    internal class MCQ : Question
    {
        public Answer CorrectAnswer { get; set; }

        public MCQ(
            string body,
            float marks,
            AnswerList answers,
            Answer correctAnswer)
            : base("MCQ", body, marks)
        {
            Answers = answers;
            CorrectAnswer = correctAnswer;
        }

        public override bool Equals(object? obj)
        {
            if (obj is int userChoice)
            {
                return userChoice == CorrectAnswer.Id;
            }

            return false;
        }

        public override int GetHashCode()
        {
            return CorrectAnswer.Id.GetHashCode();
        }
    }
}