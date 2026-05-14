using System;
using System.Speech.Recognition;
using System.Speech.Synthesis;
using System.Windows;

namespace VoiceInterviewTrainer
{
    public partial class MainWindow : Window
    {
        SpeechSynthesizer speaker;
        SpeechRecognitionEngine recognizer;

        Random random = new Random();

        InterviewQuestion currentQuestion;

        InterviewQuestion[] questions =
        {
            new InterviewQuestion
            {
                QuestionText = "Explain Dependency Injection in ASP.NET Core.",
                Keywords = "singleton,scoped,transient,service,constructor"
            },

            new InterviewQuestion
            {
                QuestionText = "Difference between Clustered and Non Clustered Index.",
                Keywords = "index,seek,sorting,performance"
            },

            new InterviewQuestion
            {
                QuestionText = "Explain JWT Authentication.",
                Keywords = "jwt,token,bearer,authorization"
            },

            new InterviewQuestion
            {
                QuestionText = "Difference between IEnumerable and IQueryable.",
                Keywords = "database,memory,deferred,execution"
            },

            new InterviewQuestion
            {
                QuestionText = "Explain Middleware in ASP.NET Core.",
                Keywords = "pipeline,request,response,next"
            }
        };

        public MainWindow()
        {
            InitializeComponent();

            speaker = new SpeechSynthesizer();

            recognizer = new SpeechRecognitionEngine();

            recognizer.SetInputToDefaultAudioDevice();

            recognizer.LoadGrammar(new DictationGrammar());

            recognizer.SpeechRecognized += Recognizer_SpeechRecognized;
        }

        private void StartInterviewBtn_Click(object sender, RoutedEventArgs e)
        {
            AskQuestion();
        }

        private void NextQuestionBtn_Click(object sender, RoutedEventArgs e)
        {
            AskQuestion();
        }

        private void AskQuestion()
        {
            currentQuestion = questions[random.Next(questions.Length)];

            QuestionText.Text = currentQuestion.QuestionText;

            AnswerBox.Text = "";

            speaker.SpeakAsync(currentQuestion.QuestionText);
        }

        private void StartListeningBtn_Click(object sender, RoutedEventArgs e)
        {
            recognizer.RecognizeAsync(RecognizeMode.Multiple);

            AnswerBox.Text = "Listening...";
        }

        private void Recognizer_SpeechRecognized(object sender, SpeechRecognizedEventArgs e)
        {
            Dispatcher.Invoke(() =>
            {
                AnswerBox.Text += " " + e.Result.Text;
            });
        }

        private void EvaluateBtn_Click(object sender, RoutedEventArgs e)
        {
            if (currentQuestion == null)
            {
                MessageBox.Show("Start interview first.");
                return;
            }

            string answer = AnswerBox.Text.ToLower();

            string[] keywords = currentQuestion.Keywords.Split(',');

            int score = 0;

            foreach (var keyword in keywords)
            {
                if (answer.Contains(keyword.ToLower()))
                {
                    score += 2;
                }
            }

            if (score > 10)
            {
                score = 10;
            }

            ScoreText.Text = score + " / 10";

            string feedback = "";

            if (score >= 8)
            {
                feedback = "Excellent Answer";
            }
            else if (score >= 5)
            {
                feedback = "Good Answer";
            }
            else
            {
                feedback = "Need Improvement";
            }

            MessageBox.Show(
                "Interview Score: " + score +
                "/10\n\nFeedback: " + feedback,
                "Result",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
    }

    public class InterviewQuestion
    {
        public string QuestionText { get; set; }

        public string Keywords { get; set; }
    }
}