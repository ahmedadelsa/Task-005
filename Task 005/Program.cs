using System;
using System.Collections.Generic;

namespace Task_005
{
    class Question
    {
        public string Text;
        public int Marks;
        public int Type;
        public string[] Options;
        public string CorrectAnswer;

        public Question(string text, int marks, int type, string[] options, string correctAnswer)
        {
            Text = text;
            Marks = marks;
            Type = type;
            Options = options;
            CorrectAnswer = correctAnswer;
        }

        public void ShowForStudent(int number)
        {
            Console.WriteLine($"{number}. {Text} ({Marks} marks)");

            if (Type == 1 && Options != null)
            {
                for (int i = 0; i < Options.Length; i++)
                {
                    Console.WriteLine($"{i + 1}) {Options[i]}");
                }
            }
            Console.Write("Your answer: ");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            
            Console.Write("How many questions do you want to add? ");
            int numberOfQuestions = int.Parse(Console.ReadLine());

            Question[] questions = new Question[numberOfQuestions];

            for (int i = 0; i < numberOfQuestions; i++)
            {
                Console.WriteLine($"\nEnter details for question {i + 1}");

                Console.Write("Enter your question: ");
                string text = Console.ReadLine();

                Console.Write("Enter marks: ");
                int marks = int.Parse(Console.ReadLine());

                Console.Write("Question type (1 - Multiple Choice, 2 - Fill in the Blank): ");
                int type = int.Parse(Console.ReadLine());

                string[] options = null;
                string correctAnswer = "";

                if (type == 1)
                {
                    Console.Write("Enter Your options: ");
                    int optionCount = int.Parse(Console.ReadLine());

                    options = new string[optionCount];
                    for (int j = 0; j < optionCount; j++)
                    {
                        Console.Write($"Option {j + 1}: ");
                        options[j] = Console.ReadLine();
                    }

                    Console.Write("Enter the correct option number: ");
                    int correctOptionNumber = int.Parse(Console.ReadLine());
                    correctAnswer = options[correctOptionNumber - 1];
                }
                else
                {
                    Console.Write("Enter the correct answer: ");
                    correctAnswer = Console.ReadLine();
                }

                questions[i] = new Question(text, marks, type, options, correctAnswer);
            }


            Console.Clear();
            Console.WriteLine("=====> Exam Start <=====");
            int score = 0;
            int totalMarks = 0;

            for (int i = 0; i < numberOfQuestions; i++)
            {
                questions[i].ShowForStudent(i + 1);
                string studentAnswer = Console.ReadLine();

                bool isCorrect = false;

                if (questions[i].Type == 1)
                {
                    int optionNumber = int.Parse(studentAnswer);
                    string chosenOption = questions[i].Options[optionNumber - 1];

                    if (chosenOption.ToLower() == questions[i].CorrectAnswer.ToLower())
                    {
                        isCorrect = true;
                    }
                }
                else
                {
                    if (studentAnswer.ToLower() == questions[i].CorrectAnswer.ToLower())
                    {
                        isCorrect = true;
                    }
                }

                if (isCorrect)
                {
                    score += questions[i].Marks;
                }

                totalMarks += questions[i].Marks;

                Console.WriteLine("=================================");
            }

            Console.WriteLine($"\nExam Finished!");
            Console.WriteLine($"Your Score: {score} / {totalMarks}");
        }
    }
}
