using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Task9.Data;
using Task9.DTOs;

namespace Task9.Controllers;

[ApiController]
[Route("api/courses")]
public class CoursesController : ControllerBase
{
    private readonly UniversityTasksDbContext _context;

    public CoursesController(UniversityTasksDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CourseDto>>> GetCourses([FromQuery] bool activeOnly = false)
    {
        var query = _context.Courses.AsNoTracking();

        if (activeOnly)
            query = query.Where(c => c.Assignments.Any(a => a.IsPublished));

        var courses = await query
            .Select(c => new CourseDto
            {
                IdCourse = c.IdCourse,
                Code = c.Code,
                Name = c.Name,
                Credits = c.Credits,
                AssignmentCount = c.Assignments.Count()
            })
            .ToListAsync();

        return Ok(courses);
    }

    [HttpGet("{idCourse}/assignments")]
    public async Task<ActionResult<IEnumerable<AssignmentDto>>> GetAssignments(
        int idCourse,
        [FromQuery] bool publishedOnly = false)
    {
        var courseExists = await _context.Courses
            .AsNoTracking()
            .AnyAsync(c => c.IdCourse == idCourse);

        if (!courseExists)
            return NotFound($"Course {idCourse} not found.");

        var query = _context.Assignments
            .AsNoTracking()
            .Where(a => a.IdCourse == idCourse);

        if (publishedOnly)
            query = query.Where(a => a.IsPublished);

        var assignments = await query
            .Select(a => new AssignmentDto
            {
                IdAssignment = a.IdAssignment,
                Title = a.Title,
                DueDate = a.DueDate,
                MaxPoints = a.MaxPoints,
                IsPublished = a.IsPublished,
                SubmissionCount = a.Submissions.Count()
            })
            .ToListAsync();

        return Ok(assignments);
    }
}
