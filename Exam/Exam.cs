using Exam_System.Questions;
using Exam_System.Subjects;

namespace Exam_System.Exam
{
    internal abstract class Exam : ICloneable, IComparable
    {
        public TimeSpan Duration { get; set; }

        public int NumberOfQuestions
        {
            get { return Questions.Count; }
        }

        public Subject Subject { get; set; }

        public QuestionList Questions { get; set; }

        public Dictionary<Question, object> Answers
            = new Dictionary<Question, object>();


        public ExamMode Mode { get; set; }




        public event Action<string>? ExamStarted;

        protected Exam(
            TimeSpan duration,
            Subject subject,
            QuestionList questions)
        {
            Duration = duration;
            Subject = subject;
            Questions = questions;

            Mode = ExamMode.Queued;
        }


        public void Start()
        {
            Mode = ExamMode.Starting;

            ExamStarted?.Invoke(
                $"{Subject.Name} Exam Started");
        }


        public void Finish()
        {
            Mode = ExamMode.Finished;
        }



        public int CompareTo(object? obj)
        {
            Exam other = obj as Exam;

            if (other == null)
                return 1;

            return Duration.CompareTo(
                other.Duration);
        }



        public virtual object Clone()
        {
            return MemberwiseClone();
        }




        public override string ToString()
        {
            return
                $"Subject: {Subject}\n" +
                $"Duration: {Duration}\n" +
                $"Mode: {Mode}";
        }

        public override bool Equals(object? obj)
        {
            if (obj is Exam other)
            {
                return Duration == other.Duration
                    && Subject.Equals(other.Subject);
            }

            return false;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(
                Duration,
                Subject);
        }




        public abstract void ShowExam();

        public abstract float StartExam();

        public float CorrectFromFile(
      string filePath)
        {
            string[] lines =
                File.ReadAllLines(filePath);

            float score = 0;

            int index = 0;
            float totalMarks = 0;

            foreach (Question q in Questions)
            {
                totalMarks += q.Marks;
                if (index >= lines.Length)
                    break;

                if (q is TrueOrFalse tf)
                {
                    int answer =
                        int.Parse(lines[index]);

                    if (tf.Equals(answer))
                        score += tf.Marks;
                }

                else if (q is MCQ mcq)
                {
                    int answer =
                        int.Parse(lines[index]);

                    if (mcq.Equals(answer))
                        score += mcq.Marks;
                }

                else if (q is MChoices multi)
                {
                    int[] answers =
                        lines[index]
                        .Split(' ')
                        .Select(int.Parse)
                        .ToArray();

                    if (multi.Equals(answers))
                        score += multi.Marks;
                }

                index++;
            }
            Console.WriteLine($"Score: {score}/{totalMarks}");
            return score;
        }

        internal enum ExamMode
        {
            Queued,
            Starting,
            Finished
        }
    }
}