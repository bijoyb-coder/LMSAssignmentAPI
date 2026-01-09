using AssgignmentModule.Models;
using AssgignmentModule.Utility;
using AssignmentModule.Models;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;
namespace AssgignmentModule.Repositories
{

    public class AIManualAssignementRepository
    {
        private readonly IConfiguration _configuration;
        private string _connectionString;


        public AIManualAssignementRepository(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public void SetBranchConnection(string branchId)
        {
            string connectionName = GetConnName(branchId);
            _connectionString = _configuration.GetConnectionString(connectionName);

            if (string.IsNullOrEmpty(_connectionString))
            {
                throw new Exception($"Connection string for '{branchId}' not found.");
            }
        }

        public string GetConnName(string p_branch_id)
        {
            string m_RetVal = "";
            int m_BranchId = Convert.ToInt32(p_branch_id);

            if (m_BranchId == 100 || m_BranchId == 21 || m_BranchId == 101)
            {
                m_RetVal = "ErpConnectionString_Surermath";
            }
            //var surerMath = [100,21,101]
            //if (surerMath.contains(m_BranchId))
            //{
            //    m_RetVal = "ErpConnectionString_Surermath";
            //}
            else if (m_BranchId == 3)
            {
                m_RetVal = "ErpConnectionString_Nit";
            }
            else if (m_BranchId >= 5 && m_BranchId <= 9)
            {
                m_RetVal = "ErpConnectionString_Gnit";
            }
            else if (m_BranchId == 61 || m_BranchId == 62 || m_BranchId == 64)
            {
                m_RetVal = "ErpConnectionString_Gkcem";
            }
            else if (m_BranchId == 4 || m_BranchId == 20 || m_BranchId == 102)
            {
                m_RetVal = "ErpConnectionString_Kalyani";
            }
            else if (m_BranchId == 10 || m_BranchId == 11 || m_BranchId == 12 || m_BranchId == 14 || m_BranchId == 15 || m_BranchId == 18 || m_BranchId == 22 || m_BranchId == 23 || m_BranchId == 24 || m_BranchId == 25 || m_BranchId == 26 || m_BranchId == 27 || m_BranchId == 28 || m_BranchId == 31 || m_BranchId == 32 || m_BranchId == 34 || m_BranchId == 35 || m_BranchId == 36 || m_BranchId == 63 || m_BranchId == 65 || m_BranchId == 66 || m_BranchId == 67)
            {
                m_RetVal = "ErpConnectionString_Ho";
            }
            else if (m_BranchId >= 51 && m_BranchId <= 55)
            {
                m_RetVal = "ErpConnectionString_Abacus";
            }
            else if (m_BranchId >= 201 && m_BranchId <= 202)
            {
                m_RetVal = "ErpConnectionString_Haldia";
            }
            else if (m_BranchId >= 301 && m_BranchId <= 305)
            {
                m_RetVal = "ErpConnectionString_Canteen";
            }
            else if (m_BranchId >= 401 && m_BranchId <= 401)
            {
                m_RetVal = "ErpConnectionString_Asansole";
            }
            else if (m_BranchId >= 500 && m_BranchId <= 510)
            {
                m_RetVal = "ErpConnectionString_Jis_Unv";
            }
            else if (m_BranchId == 600)
            {
                m_RetVal = "ErpConnectionString_Hash";
            }
            else if (m_BranchId >= 610 && m_BranchId <= 620)
            {
                m_RetVal = "ErpConnectionString_Jharkhand";
            }
            else if (m_BranchId >= 621 && m_BranchId <= 625)
            {
                m_RetVal = "ErpConnectionString_Central_Model_School";
            }
            else if (m_BranchId >= 626 && m_BranchId <= 630)
            {
                m_RetVal = "ErpConnectionString_Lbs";
            }
            else if (m_BranchId == 33)
            {
                m_RetVal = "ErpConnectionString_Jqj";
            }
            else if (m_BranchId >= 641 && m_BranchId <= 650)
            {
                m_RetVal = "ErpConnectionString_Gulzar";
            }
            else if (m_BranchId == 999)
            {
                m_RetVal = "ErpConnectionString_Digital";
            }
            return m_RetVal;

        }
        public async Task<int> SaveAssignment(Assignment assignment, string jsonData, string branchid)
        {
            try
            {
                // Get connection string for this specific call
                string connectionName = GetConnName(branchid);
                string connectionString = _configuration.GetConnectionString(connectionName);

                if (string.IsNullOrEmpty(connectionString))
                {
                    Console.WriteLine($"Error: Connection string for branch '{branchid}' not found.");
                    return -1;
                }

                JSONValidator js = new JSONValidator();
                string validJson = js.ValidateAndFixJson(jsonData);
                if (string.IsNullOrEmpty(validJson))
                {
                    Console.WriteLine("Error: Invalid JSON format");
                    return -1;
                }

                using var connection = new SqlConnection(connectionString);
                await connection.OpenAsync();

                var parameters = new DynamicParameters();
                parameters.Add("@p_Assignment_name", assignment.Assignment_name, DbType.String);
                parameters.Add("@p_Module", assignment.Module, DbType.String);
                parameters.Add("@p_user_id", assignment.Uploaded_by, DbType.String);
                parameters.Add("@p_Assignment_file_name", assignment.Assignment_file_name, DbType.String);
                parameters.Add("@p_college_id", assignment.CollegeId, DbType.Int32);
                parameters.Add("@p_batch_id", assignment.BatchId, DbType.Int32);
                parameters.Add("@p_course_id", assignment.CourseId, DbType.Int32);
                parameters.Add("@p_stream_id", assignment.StreamId, DbType.Int32);
                parameters.Add("@p_semesterId", assignment.SemesterId, DbType.Int32);
                parameters.Add("@p_sectionId", assignment.SectionId, DbType.Int32);
                parameters.Add("@p_groupId", assignment.GroupId, DbType.Int32);
                parameters.Add("@p_subjectId", assignment.SubjectId, DbType.Int32);
                parameters.Add("@p_facultyCode", assignment.FacultyCode, DbType.String);
                parameters.Add("@p_PeriodId", assignment.PeriodId, DbType.Int32);
                parameters.Add("@p_date", assignment.faculty_date, DbType.String);
                parameters.Add("@p_JsonData", validJson, DbType.String);
                parameters.Add("@p_type", assignment.assignType, DbType.String);

                var result = await connection.QueryFirstOrDefaultAsync<int>(
                    "Proc_save_assignments_Interface",
                    parameters, commandType:
                    CommandType.StoredProcedure
                );

                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in SaveAssignment: {ex.Message}");
                return -1;
            }
        }

      
        public async Task<AssignmentSearchResult> GetExistingAssignmentAsync(SaveAssignmentRequest request)
        {

            using var connection = new SqlConnection(_connectionString);
            var parameters = new DynamicParameters();

            parameters.Add("@p_Module", request.Module, DbType.String);
            parameters.Add("@p_Type", request.assignType, DbType.String);

            var result = await connection.QueryFirstOrDefaultAsync<AssignmentSearchResult>(
                "Proc_Get_Assignment_Interface",
                parameters,
                commandType: CommandType.StoredProcedure
            );



            //if (result is null)
            //    throw new Exception(Newtonsoft.Json.JsonConvert.SerializeObject(parameters.ParameterNames.Select(s => new
            //    {
            //        paraName = s,
            //        value = parameters.Get<object>(s)
            //    }).ToList()));

            return result;
        }

        public async Task<bool> AssignQuestionsToStudents(Assignment assignment, string branchid)
        {

            string connectionName = GetConnName(branchid);
            string connectionString = _configuration.GetConnectionString(connectionName);
            using var connection = new SqlConnection(connectionString);
            await connection.OpenAsync();

            var parameters = new DynamicParameters();
            parameters.Add("@P_COLLEGE_ID", assignment.CollegeId, DbType.Int32);
            parameters.Add("@P_FACULTY_CODE", assignment.FacultyCode, DbType.String);
            parameters.Add("@P_DATE", assignment.faculty_date, DbType.String);
            parameters.Add("@P_BATCH_ID", assignment.BatchId, DbType.Int32);
            parameters.Add("@P_COURSE_ID", assignment.CourseId, DbType.Int32);
            parameters.Add("@P_STREAM_ID", assignment.StreamId, DbType.Int32);
            parameters.Add("@P_SECTION_ID", assignment.SectionId, DbType.Int32);
            parameters.Add("@P_SEMESTER_ID", assignment.SemesterId, DbType.Int32);
            parameters.Add("@P_GROUP_ID", assignment.GroupId, DbType.Int32);
            parameters.Add("@P_SUBJECT_ID", assignment.SubjectId, DbType.Int32);
            parameters.Add("@P_PERIOD_ID", assignment.PeriodId, DbType.Int32);
            parameters.Add("@P_ASSIGNMENT_ID", assignment.AssignmentID, DbType.Int32);
            parameters.Add("@p_order_by", 2, DbType.Int16);
            parameters.Add("@p_disp", 3, DbType.Int16);
            parameters.Add("@p_AssignType", assignment.assignType, DbType.String);
            parameters.Add("@p_matchFlag", 0, DbType.Int16);


            try
            {
                await connection.ExecuteAsync("Proc_Assign_Questions_To_Students_Interface", parameters, commandType: CommandType.StoredProcedure);

                // Retrieve the output values
                //int assignmentId = parameters.Get<int>("@m_assignment_id");
                //string errorMessage = parameters.Get<string>("@m_err_mesg");
                //int errorCode = parameters.Get<int>("@m_err_no");

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                return false;
            }
        }

        public async Task<List<Assignment>> GetQuestionsByAssignmentIdAsync(int assignmentId, string branchId)
        {
            try
            {
                // Get connection string for this specific call
                string connectionName = GetConnName(branchId);
                string connectionString = _configuration.GetConnectionString(connectionName);

                if (string.IsNullOrEmpty(connectionString))
                {
                    throw new Exception($"Connection string for branch '{branchId}' not found.");
                }

                Console.WriteLine($"Using connection string: {connectionString}"); // Debug

                using var connection = new SqlConnection(connectionString);

                var parameters = new DynamicParameters();
                parameters.Add("@p_assignment_id", assignmentId, DbType.Int32);

                var rawData = await connection.QueryAsync<dynamic>(
                    "Proc_Get_Questions_By_AssignmentId",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                Console.WriteLine($"Total rows returned: {rawData.Count()}");

                // Debug: Print first few rows to understand structure
                int sampleCount = Math.Min(5, rawData.Count());
                for (int i = 0; i < sampleCount; i++)
                {
                    var row = rawData.ElementAt(i);
                    Console.WriteLine($"Row {i}: {System.Text.Json.JsonSerializer.Serialize(row)}");
                }

                // Rest of your transformation logic
                return TransformRawDataToAssignments(rawData);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving questions for assignment {assignmentId}: {ex.Message}");
                throw;
            }
        }



        //private List<Assignment> TransformRawDataToAssignments(IEnumerable<dynamic> rawData)
        //{
        //    var questions = new List<Assignment>();

        //    var groupedData = rawData.GroupBy(r => (int)r.QuestionId);

        //    foreach (var group in groupedData)
        //    {
        //        var firstRow = group.First();
        //        var question = new Assignment
        //        {
        //            Id = group.Key,
        //            Question = firstRow.QuestionText,
        //            IsAIGenerated = true
        //        };

        //        // Map options
        //        foreach (var row in group)
        //        {
        //            var label = row.Label?.ToString().ToUpper();
        //            var optionText = row.Optiontext?.ToString();

        //            switch (label)
        //            {
        //                case "A": question.OptionA = optionText; break;
        //                case "B": question.OptionB = optionText; break;
        //                case "C": question.OptionC = optionText; break;
        //                case "D": question.OptionD = optionText; break;
        //            }
        //        }

        //        // Determine correct answer
        //        question.CorrectAnswer = DetermineCorrectAnswerFromGroup(group.ToList());

        //        questions.Add(question);
        //    }

        //    return questions;
        //}

        private List<Assignment> TransformRawDataToAssignments(IEnumerable<dynamic> rawData)
        {
            var questions = new List<Assignment>();

            foreach (var row in rawData)
            {
                var question = new Assignment
                {
                    Id = (int)row.QuestionId,
                    Question = row.QuestionText?.ToString(),
                    Module = row.Module?.ToString(),
                    IsAIGenerated = true,

                    // Option values come directly from SP
                    OptionA = row.OptionA?.ToString(),
                    OptionB = row.OptionB?.ToString(),
                    OptionC = row.OptionC?.ToString(),
                    OptionD = row.OptionD?.ToString(),

                    // Correct answer based on AnswerKey letter (A/B/C/D)
                    CorrectAnswer = MapAnswerKey(row.AnswerKey?.ToString())
                };

                questions.Add(question);
            }

            return questions;
        }

        private string MapAnswerKey(string key)
        {
            if (string.IsNullOrWhiteSpace(key))
                return "A";

            key = key.Trim().ToUpper();

            // Accept A/B/C/D or numeric (1→A, 2→B, etc.)
            return key switch
            {
                "A" or "1" => "A",
                "B" or "2" => "B",
                "C" or "3" => "C",
                "D" or "4" => "D",
                _ => "A"
            };
        }


        private string DetermineCorrectAnswerFromGroup(List<dynamic> options)
        {
            // Defensive checks
            if (options == null || options.Count == 0)
                return "A";

            var first = options.FirstOrDefault();
            var answerKey = first?.AnswerKey?.ToString()?.Trim()?.ToUpper();

            // If AnswerKey is a single letter (A/B/C/D), accept it
            if (!string.IsNullOrEmpty(answerKey) && answerKey.Length == 1)
            {
                var valid = new[] { "A", "B", "C", "D" };
                if (Array.IndexOf(valid, answerKey) >= 0)
                    return answerKey;
            }

            // Backward compatibility: if AnswerKey stores the option text, match it to label
            foreach (var option in options)
            {
                var keyText = option.AnswerKey?.ToString();
                var optionText = option.Optiontext?.ToString();
                if (!string.IsNullOrEmpty(keyText) && !string.IsNullOrEmpty(optionText) &&
                    keyText.Equals(optionText, StringComparison.OrdinalIgnoreCase))
                {
                    return option.Label?.ToString().ToUpper() ?? "A";
                }
            }

            // Default fallback
            return "A";
        }


        public async Task<bool> AssignQuestionsToStudents(Assignment assignment, int assignmentId)
        {
            try
            {
                // Get connection string for this specific call
                string connectionName = GetConnName(assignment.BranchId);
                string connectionString = _configuration.GetConnectionString(connectionName);

                if (string.IsNullOrEmpty(connectionString))
                {
                    Console.WriteLine($"Error: Connection string for branch '{assignment.BranchId}' not found.");
                    return false;
                }

                using var connection = new SqlConnection(connectionString);
                await connection.OpenAsync();

                var parameters = new DynamicParameters();
                parameters.Add("@P_COLLEGE_ID", assignment.CollegeId, DbType.Int32);
                parameters.Add("@P_FACULTY_CODE", assignment.FacultyCode, DbType.String);
                parameters.Add("@P_DATE", assignment.faculty_date, DbType.DateTime);
                parameters.Add("@P_BATCH_ID", assignment.BatchId, DbType.Int32);
                parameters.Add("@P_COURSE_ID", assignment.CourseId, DbType.Int32);
                parameters.Add("@P_STREAM_ID", assignment.StreamId, DbType.Int32);
                parameters.Add("@P_SECTION_ID", assignment.SectionId, DbType.Int32);
                parameters.Add("@P_SEMESTER_ID", assignment.SemesterId, DbType.Int32);
                parameters.Add("@P_GROUP_ID", assignment.GroupId, DbType.Int32);
                parameters.Add("@P_SUBJECT_ID", assignment.SubjectId, DbType.Int32);
                parameters.Add("@P_PERIOD_ID", assignment.PeriodId, DbType.Int32);
                parameters.Add("@P_ASSIGNMENT_ID", assignmentId, DbType.Int32);
                parameters.Add("@p_order_by", 0, DbType.Int32);
                parameters.Add("@p_disp", 1, DbType.Int32);
                parameters.Add("@p_AssignType", assignment.assignType, DbType.String);
                parameters.Add("@p_matchFlag", 1, DbType.Int16);

                await connection.ExecuteAsync(
                    "Proc_Assign_Questions_To_Students_Interface",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in AssignQuestionsToStudents: {ex.Message}");
                return false;
            }

        }


        public async Task<bool> InsertSkippedDetailsAsync(SkipAssignmentRequest request)
        {


            try
            {


                string connectionName = GetConnName(request.BranchId);
                string connectionString = _configuration.GetConnectionString(connectionName);

                if (string.IsNullOrEmpty(connectionString))
                {
                    Console.WriteLine($"Error: Connection string for branch '{request.BranchId}' not found.");
                    return false;
                }

                using var connection = new SqlConnection(connectionString);
                await connection.OpenAsync();


                var parameters = new DynamicParameters();
                parameters.Add("@p_batch_id", request.BatchId);
                parameters.Add("@p_course_id", request.CourseId);
                parameters.Add("@p_Stream_id", request.StreamId);
                parameters.Add("@p_Semester_id", request.SemesterId);
                parameters.Add("@p_Section_id", request.SectionId);
                parameters.Add("@p_Group_id", request.GroupId);
                parameters.Add("@p_Subject_id", request.SubjectId);
                parameters.Add("@p_Faculty_code", request.FacultyCode);
                parameters.Add("@p_faculty_date", request.FacultyDate);
                parameters.Add("@p_period_id", request.PeriodId);
                parameters.Add("@p_reason", request.Reason);

                await connection.ExecuteAsync(
                   "proc_Insert_Skipped_Details",
                   parameters,
                   commandType: CommandType.StoredProcedure
               );


                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error Skipped: {ex.Message}");
                return false;
            }
        }


        public async Task<int> UpdateManualAssignmentt(Assignment assignment, string jsonData, string branchid)
        {
            try
            {
                // Use the existing connection setup
                SetBranchConnection(branchid);

                using var connection = new SqlConnection(_connectionString);
                await connection.OpenAsync();

                // Validate JSON
                JSONValidator js = new JSONValidator();
                string validJson = js.ValidateAndFixJson(jsonData);
                if (string.IsNullOrEmpty(validJson))
                {
                    Console.WriteLine("Error: Invalid JSON format for manual assignment");
                    return -1;
                }

                var parameters = new DynamicParameters();

                parameters.Add("@p_JsonData", validJson, DbType.String);
                parameters.Add("@p_Module", assignment.Module, DbType.String);
                parameters.Add("@InsertedAssignmentID", assignment.AssignmentID, DbType.String);

                var result = await connection.QueryFirstOrDefaultAsync<int>(
                    "Proc_SaveQuestions_Interface",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in SaveManualAssignment: {ex.Message}");

                return -1;
            }
        }

        public async Task<int> SaveManualAssignment(Assignment assignment, string jsonData, string branchid)
        {
            try
            {
                // Use the existing connection setup
                SetBranchConnection(branchid);

                using var connection = new SqlConnection(_connectionString);
                await connection.OpenAsync();

                // Validate JSON
                JSONValidator js = new JSONValidator();
                string validJson = js.ValidateAndFixJson(jsonData);
                if (string.IsNullOrEmpty(validJson))
                {
                    Console.WriteLine("Error: Invalid JSON format for manual assignment");
                    return -1;
                }

                var parameters = new DynamicParameters();
                parameters.Add("@p_Assignment_name", assignment.Assignment_name, DbType.String);
                parameters.Add("@p_Module", assignment.Module, DbType.String);
                parameters.Add("@p_user_id", assignment.Uploaded_by, DbType.String);
                parameters.Add("@p_course_id", assignment.CourseId, DbType.Int32);
                parameters.Add("@p_stream_id", assignment.StreamId, DbType.Int32);
                parameters.Add("@p_semesterId", assignment.SemesterId, DbType.Int32);
                parameters.Add("@p_subjectId", assignment.SubjectId, DbType.Int32);
                parameters.Add("@p_facultyCode", assignment.FacultyCode, DbType.String);
                parameters.Add("@p_batchID", assignment.BatchId, DbType.Int32);
                parameters.Add("@p_sectionID", assignment.SectionId, DbType.Int32);
                parameters.Add("@p_groupID", assignment.GroupId, DbType.Int32);
                parameters.Add("@p_period", assignment.PeriodId, DbType.Int32);
                parameters.Add("@p_date", assignment.faculty_date);
                parameters.Add("@p_JsonData", validJson, DbType.String);
                parameters.Add("@p_type", assignment.assignType, DbType.String);
                parameters.Add("@p_CollegeID", assignment.CollegeId, DbType.String);


                var result = await connection.QueryFirstOrDefaultAsync<int>(
                    "Proc_save_assignments_Interface",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in SaveManualAssignment: {ex.Message}");

                return -1;
            }
        }


        public async Task<int> UpdateManualAssignment(Assignment assignment, string jsonData, string branchid)
        {
            try
            {
                // Use the existing connection setup
                SetBranchConnection(branchid);

                using var connection = new SqlConnection(_connectionString);
                await connection.OpenAsync();

                // Validate JSON
                JSONValidator js = new JSONValidator();
                string validJson = js.ValidateAndFixJson(jsonData);
                if (string.IsNullOrEmpty(validJson))
                {
                    Console.WriteLine("Error: Invalid JSON format for manual assignment");
                    return -1;
                }

                var parameters = new DynamicParameters();
                parameters.Add("@p_Assignment_name", assignment.Assignment_name, DbType.String);
                parameters.Add("@p_Module", assignment.Module, DbType.String);
                parameters.Add("@p_JsonData", validJson, DbType.String);

                var result = await connection.QueryFirstOrDefaultAsync<int>(
                    "Proc_SaveQuestions_Interface",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in SaveManualAssignment: {ex.Message}");

                return -1;
            }
        }
        //for Pdf generation
        public async Task UpdateAssignmentFilePathAsync(int assignmentId, string fileName, string branchId)
        {
            string connectionName = GetConnName(branchId);
            string connectionString = _configuration.GetConnectionString(connectionName);

            using var connection = new SqlConnection(connectionString);
            string sql = "UPDATE Assignments SET Assignment_file_name = @FileName WHERE AssignmentId = @AssignmentId";

            await connection.ExecuteAsync(sql, new { FileName = fileName, AssignmentId = assignmentId });
        }

        public async Task<string?> GetAssignmentFileNameAsync(int assignmentId, string branchId)
        {
            try
            {
                // Dynamically get connection name and string based on branch
                string connectionName = GetConnName(branchId);
                string connectionString = _configuration.GetConnectionString(connectionName);

                if (string.IsNullOrEmpty(connectionString))
                    throw new Exception($"Connection string for branch '{branchId}' not found.");

                using var connection = new SqlConnection(connectionString);

                string query = "SELECT Assignment_file_name FROM Assignments WHERE AssignmentId = @AssignmentId";

                var result = await connection.QueryFirstOrDefaultAsync<string>(query, new { AssignmentId = assignmentId });

                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving Assignment_file_name: {ex.Message}");
                throw;
            }
        }

        public async Task<Dictionary<string, string>> GetHeaderInfoAsync(string facultyCode, int subjectId, int courseId, int streamId, int semesterId, string branchId)
        {
            SetBranchConnection(branchId);

            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            var result = new Dictionary<string, string>();

            string query = @"
            SELECT TOP 1 emph_name FROM emph WHERE emph_code = @FacultyCode;
            SELECT TOP 1 STD_SUBJECT_sSUBJECT_CODE FROM STD_SUBJECT_MASTER_NEW WHERE STD_SUBJECT_nSUBJECT_ID = @SubjectId;
            SELECT TOP 1 STD_COURSE_MASTER_sNAME FROM STD_COURSE_MASTER WHERE STD_COURSE_MASTER_nID = @CourseId;
            SELECT TOP 1 STD_STREAM_MASTER_sNAME FROM STD_STREAM_MASTER WHERE STD_STREAM_MASTER_nID = @StreamId;
            SELECT TOP 1 STD_SEMESTER_nSemNo FROM STD_SEMESTER WHERE STD_SEMESTER_nSemesterId = @SemesterId;
        ";

            using var multi = await connection.QueryMultipleAsync(query, new
            {
                FacultyCode = facultyCode,
                SubjectId = subjectId,
                CourseId = courseId,
                StreamId = streamId,
                SemesterId = semesterId
            });

            result["FacultyName"] = await multi.ReadFirstOrDefaultAsync<string>() ?? "";
            result["SubjectName"] = await multi.ReadFirstOrDefaultAsync<string>() ?? "";
            result["CourseName"] = await multi.ReadFirstOrDefaultAsync<string>() ?? "";
            result["StreamName"] = await multi.ReadFirstOrDefaultAsync<string>() ?? "";
            result["SemesterName"] = await multi.ReadFirstOrDefaultAsync<string>() ?? "";

            return result;
        }

        public async Task<SaveManualAssignmentRequest?> GetAssignmentRequestAsync(int assignmentId, string branchId)
        {
            try
            {
                SetBranchConnection(branchId);

                using var connection = new SqlConnection(_connectionString);
                await connection.OpenAsync();

                string query = @"
            SELECT 
                AssignmentId,
                Module,
                CourseId,
                StreamId,
                SemesterId,
                SubjectId,
                FacultyCode,
                assignment_date
             FROM Assignments
            WHERE AssignmentId = @AssignmentId";

                var assignment = await connection.QueryFirstOrDefaultAsync<dynamic>(query, new { AssignmentId = assignmentId });

                if (assignment == null)
                    return null;

                var request = new SaveManualAssignmentRequest
                {
                    Module = assignment.Module ?? string.Empty,
                    CollegeId = assignment.CollegeId ?? 0,
                    BatchId = assignment.BatchId ?? 0,
                    CourseId = assignment.CourseId ?? 0,
                    StreamId = assignment.StreamId ?? 0,
                    SemesterId = assignment.SemesterId ?? 0,
                    SectionId = assignment.SectionId ?? 0,
                    GroupId = assignment.GroupId ?? 0,
                    SubjectId = assignment.SubjectId ?? 0,
                    FacultyCode = assignment.FacultyCode ?? string.Empty,
                    PeriodId = assignment.PeriodId ?? 0,
                    assignmentDate = assignment.assignment_date?.ToString("yyyy-MM-dd") ?? "",
                    BranchId = branchId
                };

                return request;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetAssignmentRequestAsync: {ex.Message}");
                return null;
            }
        }


    }

}

