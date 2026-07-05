using System;
using System.Collections.Generic;
using System.Text;

namespace Exam_System
{
    internal class Student
    {
        public string Name { get; set; }

        public Student(string name)
        {
            Name = name;
        }

        public void Notify(string message)
        {
            Console.WriteLine(
                $"{Name} received notification : {message}");
        }
    }
}
