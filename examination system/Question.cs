using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace examination_system
{
    class Question
    {
        public Question(string text, string level, int marks, string correctAnswer)
        {
            Text = text;
            Level = level;
            Marks = marks;
            CorrectAnswer = correctAnswer;
        }

        public string Text { get; set; }
        public string Level { get; set; }
        public int Marks { get; set; }
        public string CorrectAnswer { get; set; }


        public virtual void Display()
        {
            Console.WriteLine($"{Text} (Level: {Level}, Marks: {Marks})");
        }
        public bool CheckAnswer(string answer)
        {
            return answer.ToLower() == CorrectAnswer.ToLower();
        }
    
    }
    class MCQ : Question
    {
        public List<string> Options { get; set; }

        public MCQ(string text, string level, int marks, string correctAnswer, List<string> options)
            : base(text, level, marks, correctAnswer)
        {
            Options = options;
        }

        public override void Display()
        {
            base.Display();
            Console.WriteLine("Options:");
            foreach (var option in Options)
            {
                Console.WriteLine($"{option}");
            }
        }
    }
    class TrueFalse : Question
    {
        public TrueFalse(string text, string level, int marks, string correctAnswer)
            : base(text, level, marks, correctAnswer)
        { }
    }
}
