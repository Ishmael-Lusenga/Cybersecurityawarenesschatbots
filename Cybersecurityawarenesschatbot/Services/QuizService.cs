using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Cybersecurityawarenesschatbot.Models;

namespace Cybersecurityawarenesschatbot.Services
{
    public class QuizService
    {
        private readonly List<QuizQuestion> _questions = new List<QuizQuestion>()
        {
            new QuizQuestion
            {
                Question = "What should you do if you receive a suspicious email?",
                CorrectAnswer = "report"
            },
            new QuizQuestion
            {
                Question = "What is the recommended minimum password length?",
                CorrectAnswer = "12"
            },
            new QuizQuestion
            {
                Question = "What security feature requires a second verification step?",
                CorrectAnswer = "mfa"
            }
        };
        private int _currentIndex = 0;

        public QuizQuestion GetCurrentQuestion()
        {
            if (_currentIndex >= _questions.Count)
                return null;

            return _questions[_currentIndex];
        }

        public bool CheckAnswer(string answer)
        {
            var current = GetCurrentQuestion();
            if (current == null)
                return false;

            bool correct = answer.Trim().ToLower().Contains(current.CorrectAnswer.ToLower());
            _currentIndex++;
            return correct;
        }

        public bool HasMoreQuestions()
        {
            return _currentIndex < _questions.Count;
        }

        public void Reset()
        {
            _currentIndex = 0;
        }
    }
}
