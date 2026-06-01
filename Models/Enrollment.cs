using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Task9.Models;

public partial class Enrollment
{
    [Key]
    public int IdEnrollment { get; set; }

    public int IdStudent { get; set; }
    public int IdCourse { get; set; }

    [Required]
    [MaxLength(50)]
    public string Status { get; set; } = null!;

    public DateTime EnrollmentDate { get; set; }

    [ForeignKey(nameof(IdStudent))]
    public virtual Student Student { get; set; } = null!;

    [ForeignKey(nameof(IdCourse))]
    public virtual Course Course { get; set; } = null!;
}
