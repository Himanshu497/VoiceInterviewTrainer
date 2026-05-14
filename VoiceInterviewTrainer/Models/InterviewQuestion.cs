namespace VoiceInterviewTrainer.Models
{
    public class InterviewQuestion
    {
        public int Id { get; set; }
        public string Category { get; set; }
        public string QuestionText { get; set; }
        public string Difficulty { get; set; }
        public string Keywords { get; set; }
    }
}