using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Task9.Data;
using Task9.DTOs;

namespace Task9.Controllers;

[ApiController]
[Route("api/students")]
public class StudentsController : ControllerBase
{
    private readonly UniversityTasksDbContext _context;

    public StudentsController(UniversityTasksDbContext context)
    {
        _context = context;
    }

    [HttpGet("{idStudent}/dashboard")]
    public async Task<ActionResult<StudentDashboardDto>> GetDashboard(int idStudent)
    {
        var dashboard = await _context.Students
            .AsNoTracking()
            .Where(s => s.IdStudent == idStudent)
            .Select(s => new StudentDashboardDto
            {
                IdStudent = s.IdStudent,
                IndexNumber = s.IndexNumber,
                FullName = s.FirstName + " " + s.LastName,
                IsActive = s.IsActive,
                Enrollments = s.Enrollments
                    .Select(e => new EnrollmentSummaryDto
                    {
                        IdEnrollment = e.IdEnrollment,
                        CourseName = e.Course.Name,
                        CourseCode = e.Course.Code,
                        Status = e.Status,
                        EnrollmentDate = e.EnrollmentDate
                    })
                    .ToList(),
                Submissions = s.Submissions
                    .Select(sub => new SubmissionSummaryDto
                    {
                        IdSubmission = sub.IdSubmission,
                        AssignmentTitle = sub.Assignment.Title,
                        RepositoryUrl = sub.RepositoryUrl,
                        Status = sub.Status,
                        Score = sub.Score,
                        SubmittedAt = sub.SubmittedAt
                    })
                    .ToList()
            })
            .FirstOrDefaultAsync();

        if (dashboard is null)
            return NotFound($"Student {idStudent} not found.");

        return Ok(dashboard);
    }
}
