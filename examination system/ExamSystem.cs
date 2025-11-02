using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace examination_system
{
    internal class ExamSystem
    {
        private List<Question> questions = new List<Question>();

        public void AddQuestion(Question question) => questions.Add(question);
        public List<Question> GetQuestions() => questions;
    }
}
