using AssgignmentModule.Services;
using Microsoft.Data.SqlClient;
using System.Data;
namespace AssgignmentModule.Repositories
{
    public class LoggingRepository
    {

        private readonly IConfiguration _configuration;
        private string _connectionString;
        private readonly RequestContext _requestContext;


        public LoggingRepository(IConfiguration configuration, RequestContext requestContext)
        {
            _configuration = configuration;
            _requestContext = requestContext;
        }
        public void SetBranchConnection(string branchId = null)
        {
            branchId ??= _requestContext.BranchId;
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
            else if (m_BranchId == 3)
            {
                m_RetVal = "ErpConnectionString_Nit";
            }
            else if (m_BranchId >= 6 && m_BranchId <= 9)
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

        public void LogToDatabase(string logType, string source, string message, string stackTrace = null, int? elapsedMs = null, string Module = null, int? BatchID = null, int? CollegeID = null, int? CourseID = null, string? FacultyCode = null, string? FacultyDate = null, int? GroupID = null, int? PeriodID = null,
            int? SectionID = null, int? SemesterId = null, int? StreamID = null, int? SubjectID = null)
        {
            SetBranchConnection();
            using var connection = new SqlConnection(_connectionString);
            using (var cmd = new SqlCommand("INSERT INTO ApiLogs (LogType, Source, Message, StackTrace, ElapsedMilliseconds,Module,BatchID,CollegeID,CourseID,FacultyCode,FacultyDate,GroupID,PeriodID,SectionID,SemesterId,StreamID,SubjectID) " +
                "VALUES (@LogType, @Source, @Message, @StackTrace, @ElapsedMs,@Module,@BatchID,@CollegeID,@CourseID,@FacultyCode,@FacultyDate,@GroupID,@PeriodID,@SectionID,@SemesterId,@StreamID,@SubjectID)", connection))
            {
                cmd.Parameters.AddWithValue("@LogType", logType);
                cmd.Parameters.AddWithValue("@Source", source);
                cmd.Parameters.AddWithValue("@Message", message);
                cmd.Parameters.AddWithValue("@StackTrace", (object)stackTrace ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ElapsedMs", (object)elapsedMs ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Module", (object)Module ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@BatchID", (object)BatchID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CollegeID", (object)CollegeID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CourseID", (object)CourseID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@FacultyCode", (object)FacultyCode ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@FacultyDate", (object)FacultyDate ?? DBNull.Value); // Fixed line
                cmd.Parameters.AddWithValue("@GroupID", (object)GroupID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@PeriodID", (object)PeriodID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@SectionID", (object)SectionID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@SemesterId", (object)SemesterId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@StreamID", (object)StreamID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@SubjectID", (object)SubjectID ?? DBNull.Value);

                connection.Open();
                cmd.ExecuteNonQuery();
            }
        }




    }
}
