using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace AssignmentModule.Models
{
    public class AIApiSettings
    {
        public string BaseUrl { get; set; }
        public string ApiKey { get; set; }
    }

    public class AssignmentViewModel
    {
        public List<Assignment> Assignments { get; set; } = new List<Assignment>();
        public bool IsAIGenerated { get; set; }
    }

    public class Assignment
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Question is required")]
        public string Question { get; set; }

        [Required(ErrorMessage = "Option A is required")]
        public string OptionA { get; set; }

        [Required(ErrorMessage = "Option B is required")]
        public string OptionB { get; set; }

        [Required(ErrorMessage = "Option C is required")]
        public string OptionC { get; set; }

        [Required(ErrorMessage = "Option D is required")]
        public string OptionD { get; set; }

        [Required(ErrorMessage = "Correct answer is required")]
        public string CorrectAnswer { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public bool IsAIGenerated { get; set; }
        public string Status { get; set; } = "Pending";

        public int AssignmentID { get; set; }
        public string Assignment_name { get; set; }
        public DateTime Assignment_date { get; set; }
        public string Module { get; set; }
        public int QuestionID { get; set; }
        public string Uploaded_by { get; set; }
        public string Assignment_file_name { get; set; }
        public int CollegeId { get; set; }

        public int BatchId { get; set; }
        public int CourseId { get; set; }
        public int StreamId { get; set; }
        public int SemesterId { get; set; }
        public int SectionId { get; set; }
        public int GroupId { get; set; }
        public int SubjectId { get; set; }
        public string FacultyCode { get; set; }
        public int PeriodId { get; set; }
        public string faculty_date { get; set; }
        public int order_by { get; set; }
        public int display { get; set; }
        public string BranchId { get; set; }
        public string  assignType { get; set; }
        public int matchFlag { get; set; }
    }

    public class AIAssignmentRequest
    {
        public string Topic { get; set; }
       
        public string BranchId { get; set; }
        public string Module { get; set; }
        public int CollegeId { get; set; }
        public int BatchId { get; set; }
        public int CourseId { get; set; }
        public int StreamId { get; set; }
        public int SemesterId { get; set; }
        public int SectionId { get; set; }
        public int GroupId { get; set; }
        public int SubjectId { get; set; }
        public string FacultyCode { get; set; }
        public int PeriodId { get; set; }
        public string FacultyDate { get; set; }
    }

    public class AIAssignmentResponse
    {
        public bool Success { get; set; }
        public List<Assignment> Questions { get; set; }
        public string Message { get; set; }
    }

    // Cohere API Models
    public class CohereGenerateRequest
    {
        [JsonPropertyName("model")]
        public string Model { get; set; } 

        [JsonPropertyName("prompt")]
        public string Prompt { get; set; }

        [JsonPropertyName("max_tokens")]
        public int MaxTokens { get; set; } = 3000;

        [JsonPropertyName("temperature")]
        public double Temperature { get; set; } = 0.7;

        [JsonPropertyName("stop_sequences")]
        public string[] StopSequences { get; set; } = new[] { "###" };
    }

    public class CohereGenerateResponse
    {
        [JsonPropertyName("message")]
        public CohereMessage Message { get; set; }

        [JsonPropertyName("text")]
        public string Text { get; set; }

        [JsonPropertyName("generations")]
        public List<Generation> Generations { get; set; }

        [JsonPropertyName("chatHistory")]
        public List<ChatHistoryItem> ChatHistory { get; set; }
    }
    public class CohereMessage
    {
        [JsonPropertyName("role")]
        public string Role { get; set; }

        [JsonPropertyName("message")]
        public string Message { get; set; }
    }

    public class Generation
    {
        [JsonPropertyName("id")]
        public string Id { get; set; }

        [JsonPropertyName("text")]
        public string Text { get; set; }

        [JsonPropertyName("finishReason")]
        public string FinishReason { get; set; }
    }
    public class ChatHistoryItem
    {
        [JsonPropertyName("role")]
        public string Role { get; set; }

        [JsonPropertyName("message")]
        public string Message { get; set; }
    }

    public class ApiQuestion
    {
        [JsonPropertyName("question")]
        public string Question { get; set; }

        [JsonPropertyName("choices")]
        public List<string> Choices { get; set; }

        [JsonPropertyName("correctAnswer")]
        public string CorrectAnswer { get; set; }
    }

    
    public class GetAssignmentQuestionsRequest
    {
        public int AssignmentId { get; set; }
        public string BranchId { get; set; }
    }

}