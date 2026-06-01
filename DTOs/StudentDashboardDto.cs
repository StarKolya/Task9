namespace Task9.DTOs;

public class StudentDashboardDto
{
    public int IdStudent { get; set; }
    public string IndexNumber { get; set; } = null!;
    public string FullName { get; set; } = null!;
    public bool IsActive { get; set; }
    public List<EnrollmentSummaryDto> Enrollments { get; set; } = new();
    public List<SubmissionSummaryDto> Submissions { get; set; } = new();
}

public class EnrollmentSummaryDto
{
    public int IdEnrollment { get; set; }
    public string CourseName { get; set; } = null!;
    public string CourseCode { get; set; } = null!;
    public string Status { get; set; } = null!;
    public DateTime EnrollmentDate { get; set; }
}

public class SubmissionSummaryDto
{
    public int IdSubmission { get; set; }
    public string AssignmentTitle { get; set; } = null!;
    public string RepositoryUrl { get; set; } = null!;
    public string Status { get; set; } = null!;
    public decimal? Score { get; set; }
    public DateTime SubmittedAt { get; set; }
}
