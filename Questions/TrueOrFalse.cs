using Exam_System.Answers;

namespace Exam_System.Questions
{
    internal class TrueOrFalse : Question
    {
        public Answer CorrectAnswer { get; set; }

        public TrueOrFalse(
            string body,
            float marks,
            int correctChoice)
            : base("True Or False", body, marks)
        {
            Answers.Add(new Answer(1, "True"));
            Answers.Add(new Answer(2, "False"));

            CorrectAnswer = Answers[correctChoice - 1];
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