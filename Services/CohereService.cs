using System.Text;
using AssgignmentModule.Models;
using AssgignmentModule.Repositories;

namespace AssgignmentModule.Services
{
    public class CohereService   
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<CohereService> _logger;
        private readonly LoggingRepository _logRepo;
        private const string ApiKey = "Oj4izq52p0V8SM2K2DnoMZVzRXxXo6iatTbWusPz"; //Production
         //private const string ApiKey = "Tb2MpCzMmMeoapOnfhlHgzoQQ1TcZI0y9LXQk2SZ";//Trial version
        private const string ApiUrl = "https://api.cohere.ai/generate";

        public CohereService(HttpClient httpClient, ILogger<CohereService> logger, LoggingRepository logRepo)
        {
            _httpClient = httpClient;
            _logger = logger;
            _logRepo = logRepo;
        }

        public async Task<string> GenerateQuestionsJsonAsync(SaveAssignmentRequest request)
        {

            string message = "";
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            //_logger.LogInformation("Calling Cohere API for module: {Module}", request.Module);
            //_logRepo.SetBranchConnection();
            //_logRepo.LogToDatabase("Info", "CohereService", $"Calling Cohere API for module: {request.Module}");
            try
            {
                message = $"Generate exactly 15 multiple choice questions about '{request.Module}'. " +
                           $"Return them in JSON format as follows:\n\n" +
                           $"{{\"questions\": [ " +
                           $"{{\"question\": \"<question text>\", " +
                           $"\"choices\": [\"<choice A>\", \"<choice B>\", \"<choice C>\", \"<choice D>\"], " +
                           $"\"correctAnswer\": \"<correct letter A,B,C, or D>\" }} ]}}";

              
                var maxTokens = Math.Max(512, 4096 - (message.Length / 4) - 100); // Subtract an additional buffer
                var requestBody = new
                {
                    model = "command-r-plus-08-2024",
                    message = message,
                    max_tokens = maxTokens
                };

                var content = new StringContent(
                   System.Text.Json.JsonSerializer.Serialize(requestBody),
                   Encoding.UTF8,
                   "application/json"
               );

                _httpClient.DefaultRequestHeaders.Clear();
                _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {ApiKey}");
                _httpClient.Timeout = TimeSpan.FromMinutes(5);

                var response = await _httpClient.PostAsync("https://api.cohere.ai/v1/chat", content);
                stopwatch.Stop();

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();

                    _logger.LogError("Cohere API failed: {StatusCode}, {Error}", response.StatusCode, errorContent);
                    _logRepo.LogToDatabase("Error", "CohereService",
                        $"API failed: StatusCode {response.StatusCode}, Error: {errorContent}", null, (int)stopwatch.ElapsedMilliseconds, request.Module, request.BatchId, request.CollegeId, request.CourseId,
                        request.FacultyCode, request.FacultyDate, request.GroupId, request.PeriodId, request.SectionId, request.SemesterId, request.StreamId, request.SubjectId);

                    throw new HttpRequestException($"Cohere API error: {response.StatusCode}, Details: {errorContent}");
                }


                //return await response.Content.ReadAsStringAsync();
                var result = await response.Content.ReadAsStringAsync();
                _logger.LogInformation("Cohere API success. Time taken: {Elapsed} ms", stopwatch.ElapsedMilliseconds);
                _logRepo.LogToDatabase("Info", "CohereService", "API success", null, (int)stopwatch.ElapsedMilliseconds, request.Module, request.BatchId, request.CollegeId, request.CourseId,
                        request.FacultyCode, request.FacultyDate, request.GroupId, request.PeriodId, request.SectionId, request.SemesterId, request.StreamId, request.SubjectId);
                return result;
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                _logger.LogError(ex, "Unhandled error calling Cohere API");
                _logRepo.LogToDatabase("Error", "CohereService", ex.Message, ex.StackTrace, (int)stopwatch.ElapsedMilliseconds, request.Module, request.BatchId, request.CollegeId, request.CourseId,
                        request.FacultyCode, request.FacultyDate, request.GroupId, request.PeriodId, request.SectionId, request.SemesterId, request.StreamId, request.SubjectId);
                throw;
            }
        }



        public class CohereOuterResponse
        {
            public string text { get; set; }  // The inner JSON is stored as a string here
        }


        public class CohereResponse
        {
            public List<CohereQuestion> questions { get; set; }
        }

        public class CohereQuestion
        {
            public string question { get; set; }
            public List<string> choices { get; set; }
            public string correctAnswer { get; set; }
            public string CO { get; set; }
        }
    }
}
