# Exam System (C# Console Application)

## Overview

Exam System is a C# Console Application that simulates a complete examination environment for teachers and students.

The project demonstrates Object-Oriented Programming concepts including:

* Inheritance
* Polymorphism
* Abstraction
* Encapsulation
* Collections
* File Handling
* Events & Delegates
* Interfaces (ICloneable, IComparable)

---

## Features

### Question Types

The system supports multiple question types:

1. True / False
2. MCQ (Choose One)
3. Multiple Choice (Choose All)

All question types inherit from the abstract `Question` class.

---

### Teacher Mode

The teacher can:

* Create a subject
* Define exam duration
* Choose exam type
* Add questions
* Assign marks
* Specify correct answers

---

### Exam Types

#### Practice Exam

* Shows questions and answers.
* Displays the correct answer after the student submits a response.

#### Final Exam

* Displays questions and choices only.
* Does not reveal the correct answers during the exam.

Both exam types inherit from the abstract `Exam` class.

---

### File Management

The system automatically generates:

#### TeacherExam.txt

Contains:

* Subject information
* Exam duration
* Questions
* Correct answers

#### StudentExam.txt

Contains:

* Subject information
* Exam duration
* Questions
* Empty answer sections for students

---

### Automatic Question Logging

Every question added to `QuestionList` is automatically logged into a text file.

This is achieved by inheriting from `List<Question>` and extending its behavior.

---

### Student Mode

Students can:

* Take the exam directly from the console.
* Receive a final score after submission.

---

### Correct From File

The teacher can:

* Load a student's answer file.
* Automatically correct answers.
* Calculate the final score.

---

### Exam States

Every exam has a status:

* Queued
* Starting
* Finished

Implemented using an `ExamMode` enumeration.

---

### Events & Delegates

When an exam starts:

* All registered students are notified.

Implemented using:

* Events
* Delegates / Action<T>

Example:

```csharp
exam.ExamStarted += student.Notify;
```

---

## Project Structure

```text
Exam System
│
├── Answers
│   ├── Answer.cs
│   └── AnswerList.cs
│
├── Questions
│   ├── Question.cs
│   ├── TrueOrFalse.cs
│   ├── MCQ.cs
│   ├── MChoices.cs
│   └── QuestionList.cs
│
├── Subjects
│   └── Subject.cs
│
├── Exam
│   ├── Exam.cs
│   ├── PracticeExam.cs
│   ├── FinalExam.cs
│   └── ExamFactory.cs
│
├── Files
│   └── ExamFile.cs
│
├── Student.cs
├── ExamBuilder.cs
└── Program.cs
```

---

## Technologies Used

* C#
* .NET
* Collections
* File I/O
* Events & Delegates
* OOP Principles

---

## Author

Developed as an Object-Oriented Programming project to simulate a real examination management system using C#.
