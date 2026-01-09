using AssgignmentModule.Models;
using AssgignmentModule.Repositories;
using AssgignmentModule.Services;
using AssignmentModule.Models;
using Azure;
using Azure.Core;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.pdf.draw;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using Org.BouncyCastle.Asn1.Ocsp;
using System.IO;
using System.Text;
using System.Text.Json;



namespace AssignmentModule.Controllers
{

    public class DisplayAssignmentController : Controller
    {

        private static List<Assignment> _assignments = new List<Assignment>();
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly AIManualAssignementRepository _assignmentRepository;
        private readonly QuestionRepository _questionRepository;
        private readonly AssgignmentModule.Services.RequestContext _requestContext;
        private readonly ILogger<CohereService> _logger;
        private readonly LoggingRepository _logRepo;
        private readonly CohereService _cohereService;
        string cohereResponse = "";
        public DisplayAssignmentController(IHttpClientFactory httpClientFactory, IConfiguration configuration, AIManualAssignementRepository assignmentRepository, CohereService cohereService, LoggingRepository logRepo, AssgignmentModule.Services.RequestContext requestContext, ILogger<CohereService> logger)
        {
            _httpClient = httpClientFactory.CreateClient();
            _configuration = configuration;
            _assignmentRepository = assignmentRepository;
            _cohereService = cohereService;
            _requestContext = requestContext;
            _logger = logger;
            _logRepo = logRepo;


        }

        public IActionResult ShowAssignment(string module, int collegeId, int batchId, int courseId, int streamId, int semesterId, int sectionId, int groupId,
                                            int subjectId, string facultyCode, int periodId, string facultyDate, string branchId, string assignmentType)
        {
            var skipRequest = new SkipAssignmentRequest
            {
                BatchId = batchId,
                CollegeId = collegeId,
                CourseId = courseId,
                StreamId = streamId,
                SemesterId = semesterId,
                SectionId = sectionId,
                GroupId = groupId,
                SubjectId = subjectId,
                FacultyCode = facultyCode,
                FacultyDate = facultyDate,
                PeriodId = periodId,
                BranchId = branchId,
                Module = (module == "undefined" || string.IsNullOrWhiteSpace(module)) ? "" : module,
                AssignmentType = assignmentType
            };

            HttpContext.Session.SetString("SkipRequest", System.Text.Json.JsonSerializer.Serialize(skipRequest));


            TempData["Module"] = (module == "undefined" || string.IsNullOrWhiteSpace(module)) ? "" : module;
            TempData["CollegeId"] = collegeId;
            TempData["BatchID"] = batchId;
            TempData["CourseId"] = courseId;
            TempData["StreamId"] = streamId;
            TempData["SemesterId"] = semesterId;
            TempData["SectionId"] = sectionId;
            TempData["GroupId"] = groupId;
            TempData["SubjectId"] = subjectId;
            TempData["FacultyCode"] = facultyCode;
            TempData["PeriodId"] = periodId;
            TempData["FacultyDate"] = facultyDate;
            TempData["BranchId"] = branchId;
            TempData["AssignmentType"] = assignmentType;



            //For Testing purpose
            //TempData["Module"] = "Astronomy";
            //TempData["CollegeId"] = 500;
            //TempData["BatchID"] = 2024;
            //TempData["CourseId"] = 131;
            //TempData["StreamId"] = 45;
            //TempData["SemesterId"] = 1270;
            //TempData["SectionId"] = 1;
            //TempData["GroupId"] = 1;
            //TempData["SubjectId"] = 9414;
            //TempData["FacultyCode"] = "JUV/0170";
            //TempData["PeriodId"] = 2;
            //TempData["FacultyDate"] = "2025/10/12";
            //TempData["BranchId"] = 500;
            //TempData["AssignmentType"] = "S";
            //HttpContext.Session.SetString("AssignmentType", TempData["AssignmentType"].ToString());

            return View();
        }




        [HttpPost]
        public async Task<IActionResult> GenerateAIAssignments([FromBody] SaveAssignmentRequest legacyRequest)
        {
            try
            {
               
                _assignmentRepository.SetBranchConnection(legacyRequest.BranchId);
                _requestContext.BranchId = legacyRequest.BranchId;



                var existingAssignment = await _assignmentRepository.GetExistingAssignmentAsync(legacyRequest);
                if (existingAssignment != null)
                {
                    HttpContext.Session.SetInt32("MatchFlag", existingAssignment.MatchFlag);
                    var MatchFlag = existingAssignment.MatchFlag;
                }


               
                if (existingAssignment != null)
                {

                    _logger.LogInformation("Assignment exists with ID: {AssignmentId}", existingAssignment.AssignmentId);
                    _logRepo.LogToDatabase("Info", "CohereService",
                        $"Assignment Exists with ID: {existingAssignment.AssignmentId}", null, 0, legacyRequest.Module, legacyRequest.BatchId, legacyRequest.CollegeId, legacyRequest.CourseId,
                        legacyRequest.FacultyCode, legacyRequest.FacultyDate, legacyRequest.GroupId, legacyRequest.SectionId, legacyRequest.SemesterId, legacyRequest.StreamId, legacyRequest.SubjectId);

                                   

                    return Ok(new
                    {
                        success = true,
                        assignmentExists = true,
                        assignmentId = existingAssignment.AssignmentId,
                        matchFlag = existingAssignment.MatchFlag,
                        message = "Assignment already exists.",
                        actionRequired = true
                    });
                }
                else
                {
                    TempData["Module"] = legacyRequest.Module;
                    var numberOfQuestions = 15;
                    cohereResponse = await _cohereService.GenerateQuestionsJsonAsync(legacyRequest);

                    TempData["CohereResponse"] = cohereResponse;
                    HttpContext.Session.SetString("CohereResponse", cohereResponse);

                    // Try to extract questions using your existing parsing logic
                    var questions = ParseGeneratedQuestions(cohereResponse, numberOfQuestions);

                    if (questions.Count >= numberOfQuestions)
                    {
                        return Json(new { success = true, data = questions.Take(numberOfQuestions).ToList() });
                    }
                    else
                    {
                        return BadRequest(new { message = "AI Cannot generate the Question!!" });
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception in GenerateAIAssignments: {ex.ToString()}");
                return BadRequest(new { message = ex.InnerException != null ? ex.Message : ex.InnerException.Message });
            }
        }


        [HttpPost]
        public async Task<IActionResult> GenerateManualAssignment([FromBody] SaveAssignmentRequest legacyRequest)
        {
            try
            {
                var skipRequestJson = HttpContext.Session.GetString("SkipRequest");
                var assignmentType = "";
                if (skipRequestJson != null)
                {
                    var skipRequest = System.Text.Json.JsonSerializer.Deserialize<SkipAssignmentRequest>(skipRequestJson);

                    assignmentType = skipRequest.AssignmentType;

                }
                _assignmentRepository.SetBranchConnection(legacyRequest.BranchId);
                _requestContext.BranchId = legacyRequest.BranchId;


                var existingAssignment = await _assignmentRepository.GetExistingAssignmentAsync(legacyRequest);
                if (existingAssignment != null)
                {
                    HttpContext.Session.SetInt32("MatchFlag", existingAssignment.MatchFlag);
                    var MatchFlag = existingAssignment.MatchFlag;
                }

                if (existingAssignment != null)
                {
                    _logger.LogInformation("Assignment exists with ID: {AssignmentId}", existingAssignment.AssignmentId);
                    _logRepo.LogToDatabase("Info", "CohereService",
                        $"Assignment Exists with ID: {existingAssignment.AssignmentId}", null, 0, legacyRequest.Module, legacyRequest.BatchId, legacyRequest.CollegeId, legacyRequest.CourseId,
                        legacyRequest.FacultyCode, legacyRequest.FacultyDate, legacyRequest.GroupId, legacyRequest.SectionId, legacyRequest.SemesterId, legacyRequest.StreamId, legacyRequest.SubjectId);

                    return Ok(new
                    {
                        success = true,
                        assignmentExists = true,
                        assignmentId = existingAssignment.AssignmentId,
                        matchFlag = existingAssignment.MatchFlag,
                        message = "Assignment already exists.",
                        actionRequired = true
                    });
                }
                else
                {

                    //return BadRequest(new { message = "AI Cannot generate the Question!!" });
                    return Json(new { success = true });

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception in GenerateAIAssignments: {ex.Message}");
                //return GenerateMockQuestions(legacyRequest.module, 15);
                return BadRequest(new { message = "AI Cannot generate the Question!!" });
            }
        }



        private List<Assignment> ExtractQuestionsWithRegex(string text, int expectedCount)
        {
            var questions = new List<Assignment>();
            var questionPattern = @"question.*?""(.*?)""";
            var choicesPattern = @"choices.*?\[(.*?)\]";
            var correctAnswerPattern = @"correctAnswer.*?""(.*?)""";

            var questionMatches = System.Text.RegularExpressions.Regex.Matches(text, questionPattern);
            var choicesMatches = System.Text.RegularExpressions.Regex.Matches(text, choicesPattern);
            var correctAnswerMatches = System.Text.RegularExpressions.Regex.Matches(text, correctAnswerPattern);

            for (int i = 0; i < Math.Min(questionMatches.Count, expectedCount); i++)
            {
                try
                {
                    var question = new Assignment
                    {
                        Id = i + 1,
                        Question = questionMatches[i].Groups[1].Value,
                        CorrectAnswer = correctAnswerMatches[i].Groups[1].Value.ToUpper() ?? "A",
                        IsAIGenerated = true
                    };

                    // Parse choices
                    var choicesText = choicesMatches[i].Groups[1].Value;
                    var choices = choicesText.Split(',').Select(c => c.Trim('"', ' ')).ToArray();

                    if (choices.Length >= 4)
                    {
                        question.OptionA = choices[0];
                        question.OptionB = choices[1];
                        question.OptionC = choices[2];
                        question.OptionD = choices[3];
                    }
                    else
                    {
                        // Fallback options
                        question.OptionA = "Option A";
                        question.OptionB = "Option B";
                        question.OptionC = "Option C";
                        question.OptionD = "Option D";
                    }

                    questions.Add(question);
                }
                catch
                {
                    // Skip problematic questions
                }
            }

            return questions;
        }
        private List<Assignment> ParseGeneratedQuestions(string generatedText, int expectedCount)
        {
            var questions = new List<Assignment>();

            try
            {
                Console.WriteLine($"Raw Cohere response: {generatedText}");

                // Step 1: Extract the actual text content from Cohere's JSON response
                var cohereResponse = JsonDocument.Parse(generatedText);
                if (cohereResponse.RootElement.TryGetProperty("text", out var textElement))
                {
                    generatedText = textElement.GetString() ?? string.Empty;
                }

                Console.WriteLine($"Extracted text: {generatedText}");

                // Step 2: Clean the text - remove markdown, code blocks, etc.
                generatedText = System.Text.RegularExpressions.Regex.Replace(generatedText, @"```json|```", "", System.Text.RegularExpressions.RegexOptions.IgnoreCase);

                // Step 3: Find JSON array
                var jsonStart = generatedText.IndexOf("[{\"question\"");
                if (jsonStart == -1)
                {
                    jsonStart = generatedText.IndexOf("{\"questions\":");
                }
                if (jsonStart == -1)
                {
                    jsonStart = generatedText.IndexOf('['); // Fallback to array start
                }

                var jsonEnd = generatedText.LastIndexOf(']') + 1;

                if (jsonStart == -1 || jsonEnd <= jsonStart)
                {
                    // Try object format
                    jsonStart = generatedText.IndexOf('{');
                    jsonEnd = generatedText.LastIndexOf('}') + 1;
                }

                if (jsonStart >= 0 && jsonEnd > jsonStart)
                {
                    var jsonContent = generatedText.Substring(jsonStart, jsonEnd - jsonStart);
                    Console.WriteLine($"JSON to parse: {jsonContent}");

                    // Step 4: Parse the JSON
                    using var doc = JsonDocument.Parse(jsonContent);
                    var root = doc.RootElement;

                    // Handle different JSON structures
                    JsonElement questionsArray;

                    if (root.ValueKind == JsonValueKind.Object && root.TryGetProperty("questions", out var questionsProp))
                    {
                        questionsArray = questionsProp;
                    }
                    else if (root.ValueKind == JsonValueKind.Array)
                    {
                        questionsArray = root;
                    }
                    else
                    {
                        // Try to find questions array in the object
                        questionsArray = root;
                    }

                    if (questionsArray.ValueKind == JsonValueKind.Array)
                    {
                        int questionNumber = 1;
                        var uniqueQuestions = new HashSet<string>(); // To prevent duplicates

                        foreach (var questionElement in questionsArray.EnumerateArray())
                        {
                            if (questionNumber > expectedCount) break;

                            try
                            {
                                var questionText = questionElement.GetProperty("question").GetString()?.Trim() ?? "";

                                // Skip if question is empty or duplicate
                                if (string.IsNullOrWhiteSpace(questionText) || uniqueQuestions.Contains(questionText))
                                    continue;

                                uniqueQuestions.Add(questionText);

                                var question = new Assignment
                                {
                                    Id = questionNumber,
                                    Question = questionText,
                                    IsAIGenerated = true
                                };

                                // Parse correct answer
                                if (questionElement.TryGetProperty("correctAnswer", out var correctAnswerProp))
                                {
                                    question.CorrectAnswer = ExtractCorrectAnswerFromJson(correctAnswerProp.GetString());
                                }
                                else
                                {
                                    question.CorrectAnswer = "A";
                                }

                                // Parse choices
                                if (questionElement.TryGetProperty("choices", out var choicesArray) &&
                                    choicesArray.ValueKind == JsonValueKind.Array)
                                {
                                    var choices = choicesArray.EnumerateArray()
                                        .Select(c => c.GetString()?.Trim() ?? "")
                                        .ToArray();

                                    if (choices.Length >= 4)
                                    {
                                        question.OptionA = choices[0];
                                        question.OptionB = choices[1];
                                        question.OptionC = choices[2];
                                        question.OptionD = choices[3];
                                    }
                                    else
                                    {
                                        // Fill missing options
                                        question.OptionA = choices.Length > 0 ? choices[0] : "Option A";
                                        question.OptionB = choices.Length > 1 ? choices[1] : "Option B";
                                        question.OptionC = choices.Length > 2 ? choices[2] : "Option C";
                                        question.OptionD = choices.Length > 3 ? choices[3] : "Option D";
                                    }
                                }
                                else
                                {
                                    // Alternative: look for optionA, optionB, etc. properties
                                    question.OptionA = questionElement.TryGetProperty("optionA", out var optA) ? optA.GetString()?.Trim() ?? "Option A" : "Option A";
                                    question.OptionB = questionElement.TryGetProperty("optionB", out var optB) ? optB.GetString()?.Trim() ?? "Option B" : "Option B";
                                    question.OptionC = questionElement.TryGetProperty("optionC", out var optC) ? optC.GetString()?.Trim() ?? "Option C" : "Option C";
                                    question.OptionD = questionElement.TryGetProperty("optionD", out var optD) ? optD.GetString()?.Trim() ?? "Option D" : "Option D";
                                }

                                // Validate the question
                                if (!string.IsNullOrWhiteSpace(question.Question) &&
                                    !string.IsNullOrWhiteSpace(question.OptionA) &&
                                    !string.IsNullOrWhiteSpace(question.OptionB) &&
                                    !string.IsNullOrWhiteSpace(question.OptionC) &&
                                    !string.IsNullOrWhiteSpace(question.OptionD) &&
                                    !string.IsNullOrWhiteSpace(question.CorrectAnswer))
                                {
                                    questions.Add(question);
                                    questionNumber++;
                                    Console.WriteLine($"Successfully parsed question {questionNumber - 1}: {question.Question}");
                                }
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"Error parsing question {questionNumber}: {ex.Message}");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in ParseGeneratedQuestions: {ex.Message}");
                // Fallback: generate mock questions
                questions = GenerateMockQuestions(expectedCount);
            }

            // If we still don't have enough questions, generate mock ones
            if (questions.Count < expectedCount)
            {
                var mockQuestions = GenerateMockQuestions(expectedCount - questions.Count);
                questions.AddRange(mockQuestions.Take(expectedCount - questions.Count));
            }

            Console.WriteLine($"Total unique questions parsed: {questions.Count}");
            return questions.Take(expectedCount).ToList();
        }

        private List<Assignment> GenerateMockQuestions(int count)
        {
            var questions = new List<Assignment>();

            for (int i = 0; i < count; i++)
            {
                questions.Add(new Assignment
                {
                    Id = i + 1,
                    Question = $"Sample question {i + 1} about health communication?",
                    OptionA = "Option A",
                    OptionB = "Option B",
                    OptionC = "Option C",
                    OptionD = "Option D",
                    CorrectAnswer = "A",
                    IsAIGenerated = false
                });
            }

            return questions;
        }
        //private List<Assignment> ParseGeneratedQuestions(string generatedText, int expectedCount)
        //{
        //    var questions = new List<Assignment>();

        //    try
        //    {
        //        Console.WriteLine($"Raw Cohere response: {generatedText}"); // Debug log

        //        // Step 1: Extract the actual text content from Cohere's JSON response
        //        var cohereResponse = JsonDocument.Parse(generatedText);
        //        if (cohereResponse.RootElement.TryGetProperty("text", out var textElement))
        //        {
        //            generatedText = textElement.GetString() ?? string.Empty;
        //        }

        //        Console.WriteLine($"Extracted text: {generatedText}"); // Debug log

        //        // Step 2: Now try to find and parse the JSON array from the extracted text
        //        var jsonStart = generatedText.IndexOf("{\"questions\":");
        //        if (jsonStart == -1)
        //        {
        //            jsonStart = generatedText.IndexOf('{'); // Fallback to any JSON start
        //        }

        //        var jsonEnd = generatedText.LastIndexOf('}') + 1;

        //        if (jsonStart >= 0 && jsonEnd > jsonStart)
        //        {
        //            var jsonContent = generatedText.Substring(jsonStart, jsonEnd - jsonStart);
        //            Console.WriteLine($"JSON to parse: {jsonContent}"); // Debug log

        //            // Step 3: Parse the questions JSON
        //            var questionsJson = JsonDocument.Parse(jsonContent);
        //            var root = questionsJson.RootElement;

        //            if (root.TryGetProperty("questions", out var questionsArray) &&
        //                questionsArray.ValueKind == JsonValueKind.Array)
        //            {
        //                int questionNumber = 1;

        //                foreach (var questionElement in questionsArray.EnumerateArray())
        //                {
        //                    if (questionNumber > expectedCount) break;

        //                    try
        //                    {
        //                        var question = new Assignment
        //                        {
        //                            Id = questionNumber,
        //                            Question = questionElement.GetProperty("question").GetString()?.Trim() ?? "",
        //                            IsAIGenerated = true
        //                        };

        //                        // Parse correct answer
        //                        if (questionElement.TryGetProperty("correctAnswer", out var correctAnswerProp))
        //                        {
        //                            question.CorrectAnswer = ExtractCorrectAnswerFromJson(correctAnswerProp.GetString());
        //                        }
        //                        else
        //                        {
        //                            question.CorrectAnswer = "A";
        //                        }

        //                        // Parse choices array
        //                        if (questionElement.TryGetProperty("choices", out var choicesArray) &&
        //                            choicesArray.ValueKind == JsonValueKind.Array)
        //                        {
        //                            var choices = choicesArray.EnumerateArray()
        //                                .Select(c => c.GetString()?.Trim() ?? "")
        //                                .ToArray();

        //                            if (choices.Length >= 4)
        //                            {
        //                                question.OptionA = choices[0];
        //                                question.OptionB = choices[1];
        //                                question.OptionC = choices[2];
        //                                question.OptionD = choices[3];
        //                            }
        //                            else
        //                            {
        //                                // Fill missing options
        //                                question.OptionA = choices.Length > 0 ? choices[0] : "Option A";
        //                                question.OptionB = choices.Length > 1 ? choices[1] : "Option B";
        //                                question.OptionC = choices.Length > 2 ? choices[2] : "Option C";
        //                                question.OptionD = choices.Length > 3 ? choices[3] : "Option D";
        //                            }
        //                        }
        //                        else
        //                        {
        //                            // Fallback options
        //                            question.OptionA = "Option A";
        //                            question.OptionB = "Option B";
        //                            question.OptionC = "Option C";
        //                            question.OptionD = "Option D";
        //                        }

        //                        // Validate the question has all required fields
        //                        if (!string.IsNullOrWhiteSpace(question.Question) &&
        //                            !string.IsNullOrWhiteSpace(question.OptionA) &&
        //                            !string.IsNullOrWhiteSpace(question.OptionB) &&
        //                            !string.IsNullOrWhiteSpace(question.OptionC) &&
        //                            !string.IsNullOrWhiteSpace(question.OptionD) &&
        //                            !string.IsNullOrWhiteSpace(question.CorrectAnswer))
        //                        {
        //                            questions.Add(question);
        //                            questionNumber++;
        //                            Console.WriteLine($"Successfully parsed question {questionNumber - 1}: {question.Question}");
        //                        }
        //                        else
        //                        {
        //                            Console.WriteLine($"Skipping invalid question - missing required fields");
        //                        }
        //                    }
        //                    catch (Exception ex)
        //                    {
        //                        Console.WriteLine($"Error parsing question {questionNumber}: {ex.Message}");
        //                    }
        //                }
        //            }
        //            else
        //            {
        //                Console.WriteLine("No 'questions' array found in JSON");
        //            }
        //        }
        //        else
        //        {
        //            Console.WriteLine("No valid JSON found in response");
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"Error in ParseGeneratedQuestions: {ex.Message}");
        //        // Fallback to regex parsing
        //        questions = ExtractQuestionsWithRegex(generatedText, expectedCount);
        //    }

        //    Console.WriteLine($"Total questions parsed: {questions.Count}");
        //    return questions;
        //}


        private string ExtractCorrectAnswerFromJson(string correctAnswer)
        {
            if (string.IsNullOrWhiteSpace(correctAnswer))
                return "A";

            // Clean the answer - remove any extra quotes or spaces
            var cleanAnswer = correctAnswer.Trim().Trim('"', '\'').ToUpper();

            // Extract just the letter (A, B, C, D)
            if (cleanAnswer.Length > 0)
            {
                var firstChar = cleanAnswer[0];
                return firstChar switch
                {
                    'A' or '1' => "A",
                    'B' or '2' => "B",
                    'C' or '3' => "C",
                    'D' or '4' => "D",
                    _ => "A"
                };
            }

            return "A";
        }




        [HttpPost]
        public async Task<IActionResult> AcceptAIAssignments([FromBody] SaveAssignmentRequest request)
        {
            try
            {
                // Try to get the stored request from Session
                var originalRequestJson = HttpContext.Session.GetString("CohereResponse");
                if (string.IsNullOrEmpty(originalRequestJson))
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "No assignment data found. Please generate questions first."
                    });
                }

                var assignment = new Assignment
                {
                    Assignment_name = $"AI Assignment - {request.Module}",
                    Module = request.Module,
                    Uploaded_by = "System",
                    Assignment_file_name = "assignment.pdf",
                    CollegeId = request.CollegeId,
                    BatchId = request.BatchId,
                    CourseId = request.CourseId,
                    StreamId = request.StreamId,
                    SemesterId = request.SemesterId,
                    SectionId = request.SectionId,
                    GroupId = request.GroupId,
                    SubjectId = request.SubjectId,
                    FacultyCode = request.FacultyCode,
                    PeriodId = request.PeriodId,
                    faculty_date = request.FacultyDate,
                    matchFlag = request.matchFlag

                };


                string cohereResponse = HttpContext.Session.GetString("CohereResponse");

                if (string.IsNullOrEmpty(cohereResponse))
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "No generated questions found. Please generate questions first."
                    });
                }

                // Save assignment and get the assignment ID
                int assignmentId = await _assignmentRepository.SaveAssignment(assignment, cohereResponse, request.BranchId);

                if (assignmentId <= 0)
                {
                    return StatusCode(500, new { success = false, message = "Error saving assignment & questions." });
                }

                // Clear the stored data after successful save
                TempData.Remove("CohereResponse");
                HttpContext.Session.Remove("CohereResponse");

                return Ok(new
                {
                    success = true,
                    message = "Assignment Generated and Saved",
                    assignmentId = assignmentId
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in AcceptAIAssignments");
                return StatusCode(500, new { success = false, message = $"Error: {ex.Message}" });
            }
        }




        [HttpPost]
        public async Task<IActionResult> SaveManualAssignment([FromBody] SaveManualAssignmentRequest request)
        {
            try
            {
                if (request == null)
                {
                    return BadRequest(new { success = false, message = "Invalid request data" });
                }

                if (request.Questions == null || !request.Questions.Any())
                {
                    return BadRequest(new { success = false, message = "No questions provided" });
                }

                _requestContext.BranchId = request.BranchId;

                var assignment = new Assignment
                {
                    Module = request.Module,
                    Uploaded_by = "System",
                    Assignment_file_name = "manual_assignment.pdf",
                    CollegeId = request.CollegeId,
                    BatchId = request.BatchId,
                    CourseId = request.CourseId,
                    StreamId = request.StreamId,
                    SemesterId = request.SemesterId,
                    SectionId = request.SectionId,
                    GroupId = request.GroupId,
                    SubjectId = request.SubjectId,
                    FacultyCode = request.FacultyCode,
                    PeriodId = request.PeriodId,
                    faculty_date = request.FacultyDate,
                    assignType = request.assignType,
                    matchFlag = request.matchFlag

                };

                assignment.Assignment_name = request.isAIAssignment
                    ? $"AI Assignment - {request.Module}"
                    : $"Manual Assignment - {request.Module}";

                // Convert manual questions to JSON format
                string jsonData = ConvertManualQuestionsToJson(request.Questions);

                // Save assignment and get the new AssignmentId
                int assignmentId = await _assignmentRepository.SaveManualAssignment(assignment, jsonData, request.BranchId);

                if (assignmentId <= 0)
                {
                    return StatusCode(500, new { success = false, message = "Error saving manual assignment & questions." });
                }


                await GenerateAssignmentPdfAsync(assignmentId, request.BranchId, request);


                _logRepo.LogToDatabase(
                    logType: "Information",
                    source: "SaveManualAssignment",
                    message: $"Assignment created successfully with {request.Questions.Count} questions.",
                    Module: request.Module,
                    BatchID: request.BatchId,
                    CollegeID: request.CollegeId,
                    CourseID: request.CourseId,
                    FacultyCode: request.FacultyCode,
                    FacultyDate: request.FacultyDate,
                    GroupID: request.GroupId,
                    PeriodID: request.PeriodId,
                    SectionID: request.SectionId,
                    SemesterId: request.SemesterId,
                    StreamID: request.StreamId,
                    SubjectID: request.SubjectId
                );


                await AllocateQuestionsAsync(new AllocateQuestionsRequest
                {
                    AssignmentId = assignmentId,
                    BranchId = request.BranchId,
                    CollegeId = request.CollegeId,
                    BatchId = request.BatchId,
                    CourseId = request.CourseId,
                    StreamId = request.StreamId,
                    SemesterId = request.SemesterId,
                    SectionId = request.SectionId,
                    GroupId = request.GroupId,
                    SubjectId = request.SubjectId,
                    FacultyCode = request.FacultyCode,
                    FacultyDate = request.FacultyDate,
                    PeriodId = request.PeriodId,
                    AssignType = request.assignType,
                    matchFlag=request.matchFlag
                });



                return Ok(new
                {
                    success = true,
                    message = "Assignment saved,allocated and PDF generated successfully.",
                    assignmentId = assignmentId
                    //pdfDownloadUrl = downloadUrl
                });

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in SaveManualAssignment");

                _logRepo.LogToDatabase(
                    logType: "Error",
                    source: "SaveManualAssignment",
                    message: $"Failed to save assignment: {ex.Message}",
                    stackTrace: ex.StackTrace,
                    Module: request?.Module,
                    BatchID: request?.BatchId,
                    CollegeID: request?.CollegeId,
                    CourseID: request?.CourseId,
                    FacultyCode: request?.FacultyCode,
                    FacultyDate: request?.FacultyDate,
                    GroupID: request?.GroupId,
                    PeriodID: request?.PeriodId,
                    SectionID: request?.SectionId,
                    SemesterId: request?.SemesterId,
                    StreamID: request?.StreamId,
                    SubjectID: request?.SubjectId
                );

                return StatusCode(500, new { success = false, message = $"Error: {ex.Message}" });
            }
        }


        [HttpPost]
        public async Task<IActionResult> UpdateManualAssignment([FromBody] SaveManualAssignmentRequest request)
        {
            try
            {
                if (request == null)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Invalid request data"
                    });
                }

                if (request.Questions == null || !request.Questions.Any())
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "No questions provided"
                    });
                }

                _requestContext.BranchId = request.BranchId;

                var assignment = new Assignment
                {
                    Assignment_name = $"Manual Assignment - {request.Module}",
                    Module = request.Module,
                    Uploaded_by = "System",
                    Assignment_file_name = "manual_assignment.pdf",
                    CollegeId = request.CollegeId,
                    BatchId = request.BatchId,
                    CourseId = request.CourseId,
                    StreamId = request.StreamId,
                    SemesterId = request.SemesterId,
                    SectionId = request.SectionId,
                    GroupId = request.GroupId,
                    SubjectId = request.SubjectId,
                    FacultyCode = request.FacultyCode,
                    PeriodId = request.PeriodId,
                    faculty_date = request.FacultyDate,
                    AssignmentID = request.AssignmentId,
                    assignType = request.assignType

                };

                // Convert manual questions to JSON format
                string jsonData = ConvertManualQuestionsToJson(request.Questions);

                // Save assignment and get the assignment ID
                int assignmentId = await _assignmentRepository.UpdateManualAssignmentt(assignment, jsonData, request.BranchId);

                if (assignmentId <= 0)
                {
                    return StatusCode(500, new
                    {
                        success = false,
                        message = "Error saving manual assignment & questions."
                    });
                }

                await AllocateQuestionsAsync(new AllocateQuestionsRequest
                {
                    AssignmentId = assignmentId,
                    BranchId = request.BranchId,
                    CollegeId = request.CollegeId,
                    BatchId = request.BatchId,
                    CourseId = request.CourseId,
                    StreamId = request.StreamId,
                    SemesterId = request.SemesterId,
                    SectionId = request.SectionId,
                    GroupId = request.GroupId,
                    SubjectId = request.SubjectId,
                    FacultyCode = request.FacultyCode,
                    FacultyDate = request.FacultyDate,
                    PeriodId = request.PeriodId,
                    AssignType = request.assignType
                });

                await GenerateAssignmentPdfAsync(assignmentId, request.BranchId, request);

                // Log successful manual assignment creation
                _logRepo.LogToDatabase(
                    logType: "Information",
                    source: "SaveManualAssignment",
                    message: $"Manual assignment created successfully with {request.Questions.Count} questions. Assignment ID: {assignmentId}",
                    Module: request.Module,
                    BatchID: request.BatchId,
                    CollegeID: request.CollegeId,
                    CourseID: request.CourseId,
                    FacultyCode: request.FacultyCode,
                    FacultyDate: request.FacultyDate,
                    GroupID: request.GroupId,
                    PeriodID: request.PeriodId,
                    SectionID: request.SectionId,
                    SemesterId: request.SemesterId,
                    StreamID: request.StreamId,
                    SubjectID: request.SubjectId
                );


                return Ok(new
                {
                    success = true,
                    message = $"Assignment updated,allocated  with {request.Questions.Count} questions",
                    assignmentId = assignmentId
                });

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in SaveManualAssignment");

                // Log the error
                _logRepo.LogToDatabase(
                    logType: "Error",
                    source: "SaveManualAssignment",
                    message: $"Failed to save manual assignment: {ex.Message}",
                    stackTrace: ex.StackTrace,
                    Module: request?.Module,
                    BatchID: request?.BatchId,
                    CollegeID: request?.CollegeId,
                    CourseID: request?.CourseId,
                    FacultyCode: request?.FacultyCode,
                    FacultyDate: request?.FacultyDate,
                    GroupID: request?.GroupId,
                    PeriodID: request?.PeriodId,
                    SectionID: request?.SectionId,
                    SemesterId: request?.SemesterId,
                    StreamID: request?.StreamId,
                    SubjectID: request?.SubjectId
                );

                return StatusCode(500, new
                {
                    success = false,
                    message = $"Error: {ex.Message}"
                });
            }
        }

        private string ConvertManualQuestionsToJson(List<ManualQuestion> questions)
        {
            var jsonObject = new
            {
                assignment = new
                {
                    questions = questions.Select(q => new
                    {
                        questionNumber = q.QuestionNumber,
                        questionText = q.QuestionText,
                        options = new
                        {
                            A = q.OptionA,
                            B = q.OptionB,
                            C = q.OptionC,
                            D = q.OptionD
                        },
                        correctAnswer = q.CorrectAnswer
                    }).ToList()
                }
            };

            return JsonSerializer.Serialize(jsonObject, new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });
        }


        [HttpPost]
        public async Task<IActionResult> AllocateQuestionsToStudents([FromBody] AllocateQuestionsRequest request)
        {
            try
            {
                if (request == null || request.AssignmentId <= 0)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Invalid request data or assignment ID."
                    });
                }

                // Set branch connection
                _assignmentRepository.SetBranchConnection(request.BranchId);
                _requestContext.BranchId = request.BranchId;

                var assignment = new Assignment
                {
                    CollegeId = request.CollegeId,
                    FacultyCode = request.FacultyCode,
                    faculty_date = request.FacultyDate,
                    BatchId = request.BatchId,
                    CourseId = request.CourseId,
                    StreamId = request.StreamId,
                    SectionId = request.SectionId,
                    SemesterId = request.SemesterId,
                    GroupId = request.GroupId,
                    SubjectId = request.SubjectId,
                    PeriodId = request.PeriodId,
                    BranchId = request.BranchId,
                    assignType = request.AssignType,

                };

                bool isAllocated = await _assignmentRepository.AssignQuestionsToStudents(assignment, request.AssignmentId);

                if (isAllocated)
                {
                    _logger.LogInformation("Questions allocated successfully for assignment ID: {AssignmentId}", request.AssignmentId);

                    return Ok(new
                    {
                        success = true,
                        message = "Questions allocated to students successfully!"
                    });
                }
                else
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Failed to allocate questions to students."
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error allocating questions to students for assignment ID: {AssignmentId}", request?.AssignmentId);
                return StatusCode(500, new
                {
                    success = false,
                    message = $"Error allocating questions to students: {ex.Message}"
                });
            }
        }
        public IActionResult GetAssignments()
        {
            return Json(new { data = _assignments });
        }
        public async Task<bool> AllocateQuestionsAsync(AllocateQuestionsRequest request)
        {
            _assignmentRepository.SetBranchConnection(request.BranchId);
            _requestContext.BranchId = request.BranchId;

            var assignment = new Assignment
            {
                CollegeId = request.CollegeId,
                FacultyCode = request.FacultyCode,
                faculty_date = request.FacultyDate,
                BatchId = request.BatchId,
                CourseId = request.CourseId,
                StreamId = request.StreamId,
                SectionId = request.SectionId,
                SemesterId = request.SemesterId,
                GroupId = request.GroupId,
                SubjectId = request.SubjectId,
                PeriodId = request.PeriodId,
                BranchId = request.BranchId,
                assignType = request.AssignType,
                matchFlag =1
                //request.matchFlag
            };

            return await _assignmentRepository.AssignQuestionsToStudents(assignment, request.AssignmentId);
        }

        [HttpPost]
        public async Task<IActionResult> SkipAssignment([FromBody] SkipAssignmentRequest request)
        {
            if (string.IsNullOrEmpty(request.BranchId))
                return BadRequest(new { success = false, message = "BranchId is required!" });

            bool isSkipped = await _assignmentRepository.InsertSkippedDetailsAsync(request);

            return Ok(new { success = true });
        }

        //[HttpPost]
        //public async Task<IActionResult> SkipAssignment([FromBody] SkipAssignmentRequest request)
        //{
        //    try
        //    {
        //        var skipRequestJson = HttpContext.Session.GetString("SkipRequest");
        //        if (string.IsNullOrEmpty(skipRequestJson))
        //        {
        //            return BadRequest(new { success = false, message = "Skip request data not found!" });
        //        }

        //        var skipRequest = System.Text.Json.JsonSerializer.Deserialize<SkipAssignmentRequest>(skipRequestJson);

        //        // Add the reason from the request body
        //        skipRequest.Reason = request.Reason;

        //        // Clear session after use if needed
        //        HttpContext.Session.Remove("SkipRequest");

        //        // Now skipRequest.BranchId should not be null
        //        if (string.IsNullOrEmpty(skipRequest.BranchId))
        //        {
        //            return BadRequest(new { success = false, message = "BranchId is required!" });
        //        }

        //        bool isSkipped = await _assignmentRepository.InsertSkippedDetailsAsync(skipRequest);

        //        if (isSkipped)
        //        {
        //            return Ok(new
        //            {
        //                success = true,
        //                message = "Skipped Assignment Process!"
        //            });
        //        }
        //        else
        //        {
        //            return BadRequest(new
        //            {
        //                success = false,
        //                message = "Skipped Process failed!"
        //            });
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Skipped Process failed!", 0);
        //        return StatusCode(500, new
        //        {
        //            success = false,
        //            message = $"Skipped Process failed: {ex.Message}"
        //        });
        //    }
        //}





        [HttpPost]
        public async Task<IActionResult> GetExistingAssignmentQuestions([FromBody] GetAssignmentQuestionsRequest request)
        {
            try
            {
                if (request == null || request.AssignmentId <= 0)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Invalid assignment ID."
                    });
                }

                // Pass branchId to the repository method
                var questions = await _assignmentRepository.GetQuestionsByAssignmentIdAsync(request.AssignmentId, request.BranchId);

                if (questions == null || !questions.Any())
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "No questions found for this assignment."
                    });
                }

                return Ok(new
                {
                    success = true,
                    data = questions,
                    message = $"Retrieved {questions.Count} questions from existing assignment."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving assignment questions for ID: {AssignmentId}", request?.AssignmentId);
                return StatusCode(500, new
                {
                    success = false,
                    message = $"Error retrieving assignment questions: {ex.Message}"
                });
            }
        }

        [HttpPost]
        public async Task<IActionResult> AllocateExistingAssignmentToStudents([FromBody] AllocateExistingRequest request)
        {
            try
            {
                var assignment = new Assignment
                {
                    AssignmentID = request.AssignmentId,
                    CollegeId = request.CollegeId,
                    BatchId = request.BatchId,
                    CourseId = request.CourseId,
                    StreamId = request.StreamId,
                    SemesterId = request.SemesterId,
                    SectionId = request.SectionId,
                    GroupId = request.GroupId,
                    SubjectId = request.SubjectId,
                    FacultyCode = request.FacultyCode,
                    PeriodId = request.PeriodId,
                    faculty_date = request.FacultyDate,
                    BranchId = request.BranchId,
                    assignType = request.AssignType,
                    matchFlag = request.MatchFlag
                };

                var result = await _assignmentRepository.AssignQuestionsToStudents(assignment, request.BranchId);

                if (result)
                {
                    _logger.LogInformation("Successfully allocated existing assignment {AssignmentId} to students", request.AssignmentId);
                    return Ok(new
                    {
                        success = true,
                        message = "Assignment successfully allocated to students!"
                    });
                }
                else
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Failed to allocate assignment to students."
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error allocating existing assignment {AssignmentId} to students", request.AssignmentId);
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error allocating assignment to students."
                });
            }
        }




        private async Task<FileContentResult> GenerateAssignmentPdfAsync(int assignmentId, string branchId, SaveManualAssignmentRequest request)
        {
            var questions = await _assignmentRepository.GetQuestionsByAssignmentIdAsync(assignmentId, branchId);
            if (questions == null || questions.Count == 0)
                throw new Exception("No questions found for assignment");

            var headerInfo = await _assignmentRepository.GetHeaderInfoAsync(
                request.FacultyCode,
                request.SubjectId,
                request.CourseId,
                request.StreamId,
                request.SemesterId,
                branchId);

            string facultyName = headerInfo.GetValueOrDefault("FacultyName", "N/A");
            string paperCode = headerInfo.GetValueOrDefault("SubjectName", "N/A");
            string courseName = headerInfo.GetValueOrDefault("CourseName", "N/A");
            string streamName = headerInfo.GetValueOrDefault("StreamName", "N/A");
            string semesterName = headerInfo.GetValueOrDefault("SemesterName", "N/A");

            string facultyCode = request.FacultyCode ?? "N/A";
            string period = request.PeriodId.ToString();
            string date = DateTime.TryParse(request.assignmentDate, out DateTime parsedDate)
                ? parsedDate.ToString("dd-MM-yyyy")
                : DateTime.Now.ToString("dd-MM-yyyy");

            using var ms = new MemoryStream();
            Document document = new Document(PageSize.A4, 45, 45, 40, 35);
            PdfWriter.GetInstance(document, ms);
            document.Open();

            var fontTitle = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 16);
            var fontHeader = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10);
            var fontNormal = FontFactory.GetFont(FontFactory.HELVETICA, 10);
            var fontAnswer = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10, BaseColor.Blue);

            var title = new Paragraph($"{request.Module} - Assignment", fontTitle)
            { Alignment = Element.ALIGN_CENTER, SpacingAfter = 10f };
            document.Add(title);

            PdfPTable headerTable = new PdfPTable(2) { WidthPercentage = 100 };
            headerTable.SetWidths(new float[] { 50, 50 });

            PdfPTable leftTable = new PdfPTable(1) { WidthPercentage = 100 };
            leftTable.AddCell(new PdfPCell(new Phrase($"Faculty Name: {facultyName}", fontHeader)) { Border = 0, PaddingBottom = 3f });
            leftTable.AddCell(new PdfPCell(new Phrase($"Faculty Code: {facultyCode}", fontHeader)) { Border = 0, PaddingBottom = 3f });
            leftTable.AddCell(new PdfPCell(new Phrase($"Assignment Date: {date}", fontHeader)) { Border = 0, PaddingBottom = 3f });
            leftTable.AddCell(new PdfPCell(new Phrase($"Paper Code: {paperCode}", fontHeader)) { Border = 0 });

            PdfPTable rightTable = new PdfPTable(1) { WidthPercentage = 100 };
            rightTable.AddCell(new PdfPCell(new Phrase($"Course: {courseName}", fontHeader)) { Border = 0, PaddingBottom = 3f });
            rightTable.AddCell(new PdfPCell(new Phrase($"Stream: {streamName}", fontHeader)) { Border = 0, PaddingBottom = 3f });
            rightTable.AddCell(new PdfPCell(new Phrase($"Semester: {semesterName}", fontHeader)) { Border = 0 });

            headerTable.AddCell(new PdfPCell(leftTable) { Border = 0, PaddingRight = 10f });
            headerTable.AddCell(new PdfPCell(rightTable) { Border = 0, PaddingLeft = 10f });
            document.Add(headerTable);

            var line = new iTextSharp.text.pdf.draw.LineSeparator(2f, 100f, BaseColor.Black, Element.ALIGN_CENTER, -2f);
            document.Add(new Chunk(line));
            document.Add(Chunk.Newline);

            int count = 1;
            foreach (var q in questions)
            {
                document.Add(new Paragraph($"{count}) {q.Question}", fontNormal));
                document.Add(new Paragraph($"   A. {q.OptionA}", fontNormal));
                document.Add(new Paragraph($"   B. {q.OptionB}", fontNormal));
                document.Add(new Paragraph($"   C. {q.OptionC}", fontNormal));
                document.Add(new Paragraph($"   D. {q.OptionD}", fontNormal));

                string correctAnswerText = q.CorrectAnswer switch
                {
                    "A" => q.OptionA,
                    "B" => q.OptionB,
                    "C" => q.OptionC,
                    "D" => q.OptionD,
                    _ => ""
                };

                if (!string.IsNullOrEmpty(correctAnswerText))
                    document.Add(new Paragraph($"   ✅ Correct Answer: {q.CorrectAnswer}. {correctAnswerText}", fontAnswer));

                document.Add(Chunk.Newline);
                count++;
            }

            document.Close();

            // return PDF directly
            ms.Position = 0;
            return new FileContentResult(ms.ToArray(), "application/pdf")
            {
                FileDownloadName = null // ensures inline display
            };
        }



        [HttpGet("DisplayAssignment/DownloadAssignment/{assignmentId}")]
        public async Task<IActionResult> DownloadAssignment(int assignmentId, string branchId)
        {
            string folderPath = _configuration["AssignmentSettings:PdfFolderPath"];
            if (string.IsNullOrEmpty(folderPath))
            {
                folderPath = Path.Combine(Directory.GetCurrentDirectory(), "AssignmentsPDF");
            }

            var fileName = await _assignmentRepository.GetAssignmentFileNameAsync(assignmentId, branchId);
            if (string.IsNullOrEmpty(fileName))
                return NotFound(new { message = "File not found" });

            string filePath = Path.Combine(folderPath, fileName);

            if (!System.IO.File.Exists(filePath))
                return NotFound(new { message = "File does not exist on server" });

            var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            //return new FileStreamResult(stream, "application/pdf")
            //{
            //    FileDownloadName = fileName
            //};
            Response.Headers.Add("Content-Disposition", $"inline; filename={fileName}");
            return new FileStreamResult(stream, "application/pdf");
        }



        [HttpGet]
        [Route("api/Assignment/GeneratePdf/{assignmentId}")]
        public async Task<IActionResult> GeneratePdf(int assignmentId, string branchId)
        {
            try
            {
                // Get assignment details from DB
                var request = await _assignmentRepository.GetAssignmentRequestAsync(assignmentId, branchId);
                if (request == null)
                    return NotFound(new { success = false, message = "Assignment not found" });

                // Generate PDF directly in memory (no file saving)
                var pdfResult = await GenerateAssignmentPdfAsync(assignmentId, branchId, request);

                // Make browser render PDF inline
                Response.Headers.Add("Content-Disposition", "inline");

                return pdfResult; // this is FileContentResult returned by the in-memory method
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }




    }
}