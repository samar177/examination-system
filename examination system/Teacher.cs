using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace examination_system
{
    internal class Teacher
    {
        public Question CreateQuestion()
        {
            Console.Write("Enter question type (MCQ/TF): ");
            string Type = Console.ReadLine().ToUpper();

            Console.Write("Enter the question text: ");
            string text = Console.ReadLine();

            Console.Write("Enter level (Easy/Medium/Hard): ");
            string level = Console.ReadLine();

            Console.Write("Enter marks: ");
            int marks = int.Parse(Console.ReadLine());

            Console.Write("Enter correct answer: ");
            string correctAnswer = Console.ReadLine().Trim();

            if (Type == "MCQ")
            {
                List<string> options = new List<string>();
                Console.Write("How many options? ");
                int count = int.Parse(Console.ReadLine());

                for (int i = 1; i <= count; i++)
                {
                    Console.Write($"Enter option {i}: ");
                    options.Add(Console.ReadLine());
                }
                return new MCQ(text, level, marks, correctAnswer, options);
            }
            else if (Type == "TF")
            {
                return new TrueFalse(text, level, marks, correctAnswer);
            }

            Console.WriteLine("Invalid Question Type!");
            return null;
        }
    }

}

