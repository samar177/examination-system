namespace examination_system
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ExamSystem exam = new ExamSystem();
            Teacher teacher = new Teacher();
            Student student = new Student("Student1");

            while (true)
            {
                Console.Write("Enter mode (Teacher/Student/Exit): ");
                string mode = Console.ReadLine().ToLower();

                if (mode == "teacher")
                {
                    Question question = teacher.CreateQuestion();
                    if (question != null)
                    {
                        exam.AddQuestion(question);
                        Console.WriteLine("Question added successfully");
                    }
                }
                else if (mode == "student")
                {
                    student.TakeExam(exam);
                    student.ShowResult();
                }
                else if (mode == "exit")
                {
                    Console.WriteLine("Program ended");
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid choice. Try again");
                }
            }
        }
    }
}