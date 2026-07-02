using Exam_System.Questions;

namespace Exam_System
{
    internal class QuestionList : List<Question>
    {
        private string fileName;

        public QuestionList(string fileName)
        {
            this.fileName = fileName;
        }

        public new void Add(Question q)
        {
            base.Add(q);

            File.AppendAllText(
                fileName,
                q.ToString() +
                "\n------------------\n");
        }
    }
}