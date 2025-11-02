using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace examination_system
{
    internal class Student
    {
        public string Name { get; set; }
        public int Score { get; set; }

        public Student(string name)
        {
            Name = name;
            Score = 0;
        }

        public void TakeExam(ExamSystem examSystem)
        {
            var questions = examSystem.GetQuestions();

            foreach (var question in questions)
            {
                question.Display();
                Console.Write("Your Answer: ");
                string answer = Console.ReadLine();

                if (question.CheckAnswer(answer))
                {
                    Score += question.Marks;
                }
            }
        }

        public void ShowResult()
        {
            Console.WriteLine($"\n{this.Name}, your total score is: {this.Score}\n");
        }
    }
}

