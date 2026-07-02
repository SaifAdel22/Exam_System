using Exam_System.Answers;

namespace Exam_System.Questions
{
    internal abstract class Question
    {
        public string Header { get; set; }
        public string Body { get; set; }
        public float Marks { get; set; }

        public AnswerList Answers { get; set; }

        protected Question(string header, string body, float marks)
        {
            Header = header;
            Body = body;
            Marks = marks;
            Answers = new AnswerList();
        }

        public override string ToString()
        {
            string result =
                $"{Header}\n" +
                $"{Body}\n" +
                $"Marks: {Marks}\n";

            foreach (Answer answer in Answers)
            {
                result += answer + "\n";
            }

            return result;
        }
    }
}