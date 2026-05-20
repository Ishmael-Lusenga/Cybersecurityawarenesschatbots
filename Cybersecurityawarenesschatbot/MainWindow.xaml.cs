using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Cybersecurityawarenesschatbot.Services;

namespace Cybersecurityawarenesschatbot
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly ChatbotService _chatbotService;
        private readonly QuizService _quizService;
        private readonly LoggingService _loggingService;

        private readonly string[] _reminders =
        {
            "Reminder: Never share your passwords.",
            "Reminder: Enable multi-factor authentication.",
            "Reminder: Verify links before clicking.",
            "Reminder: Keep your software updated.",
            "Reminder: Use unique passwords for every account.",
            "Reminder: Do not open attachments from unknown senders."
        };
        private readonly Random _random = new Random();

        public MainWindow()
        {
            InitializeComponent();

            // Initialize services
            _chatbotService = new ChatbotService();
            _quizService = new QuizService();
            _loggingService = new LoggingService();

            // Initial UI state
            ChatListBox.Items.Add("Bot: Welcome to the Cybersecurity Awareness Chatbot!");
            ChatListBox.Items.Add("Bot: Ask me about passwords, phishing, malware, VPNs, or MFA.");

            LoadQuizQuestion();
            ShowRandomReminder();

            // Log startup event
            _loggingService.Log("Application started.");

            // Focus the chat input box
            InputTextBox.Focus();
        }

        private void SendButton_Click(object sender, RoutedEventArgs e)
        {
            string userInput = InputTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(userInput))
                return;
            ChatListBox.Items.Add($"You: {userInput}");

            string response = _chatbotService.GetResponse(userInput); ChatListBox.Items.Add($"Bot: {response}"); _loggingService.Log($"User asked: {userInput}"); InputTextBox.Clear(); ChatListBox.ScrollIntoView(ChatListBox.Items[ChatListBox.Items.Count - 1]);
        }
        private void SubmitQuizButton_Click(object sender, RoutedEventArgs e)
        {
            string answer = QuizAnswerTextBox.Text.Trim(); if (string.IsNullOrWhiteSpace(answer)) return; bool correct = _quizService.CheckAnswer(answer); MessageBox.Show(correct ? "Correct!" : "Incorrect."); _loggingService.Log($"Quiz answered: {answer} ({(correct ? "Correct" : "Incorrect")})"); QuizAnswerTextBox.Clear(); if (_quizService.HasMoreQuestions())
            {
                LoadQuizQuestion();
            }
            else
            {
                QuizQuestionTextBlock.Text = "Quiz complete!";
                MessageBox.Show("You have completed the quiz.");
            }
        }

        private void LoadQuizQuestion()
        {
            var question = _quizService.GetCurrentQuestion();

            if (question != null)
                QuizQuestionTextBlock.Text = question.Question;
        }

        private void ShowRandomReminder()
        {
            ReminderTextBlock.Text = _reminders[_random.Next(_reminders.Length)];
            _loggingService.Log("Displayed a reminder.");
        }
    }
}
        
    
