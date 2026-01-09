namespace AssgignmentModule.Models
{
    public class LegacyAssignmentRequest
    {
        
            public string module { get; set; }
            public int collegeId { get; set; }
            public int batchId { get; set; }
            public int courseId { get; set; }
            public int streamId { get; set; }
            public int semesterId { get; set; }
            public int sectionId { get; set; }
            public int groupId { get; set; }
            public int subjectId { get; set; }
            public string facultyCode { get; set; }
            public int periodId { get; set; }
            public string facultyDate { get; set; }
            public string branchId { get; set; }
        }
    
}
