namespace AssgignmentModule.Models
{
    public class ManualQuestion
    {
        public int QuestionNumber { get; set; }
        public string QuestionText { get; set; }
        public string OptionA { get; set; }
        public string OptionB { get; set; }
        public string OptionC { get; set; }
        public string OptionD { get; set; }
        public string CorrectAnswer { get; set; }
    }

    public class SaveManualAssignmentRequest
    {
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
        public string BranchId { get; set; }
        public List<ManualQuestion> Questions { get; set; }
        public int AssignmentId { get; set; }
        public bool isAIAssignment { get; set; }
        public string assignType { get; set; }
        public string assignmentDate { get; set; }
        public int  matchFlag { get; set; }
    }
}
