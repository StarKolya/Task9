using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Task9.Models;

public partial class Assignment
{
    [Key]
    public int IdAssignment { get; set; }

    public int IdCourse { get; set; }

    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public DateTime DueDate { get; set; }

    public decimal MaxPoints { get; set; }

    public bool IsPublished { get; set; }

    [ForeignKey(nameof(IdCourse))]
    public virtual Course Course { get; set; } = null!;

    public virtual ICollection<Submission> Submissions { get; set; } = new List<Submission>();
}
