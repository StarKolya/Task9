using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Task9.Models;

public partial class Submission
{
    [Key]
    public int IdSubmission { get; set; }

    public int IdAssignment { get; set; }
    public int IdStudent { get; set; }

    [Required]
    [MaxLength(500)]
    public string RepositoryUrl { get; set; } = null!;

    [Required]
    [MaxLength(50)]
    public string Status { get; set; } = null!;

    public decimal? Score { get; set; }

    public string? Feedback { get; set; }

    public DateTime SubmittedAt { get; set; }

    [ForeignKey(nameof(IdAssignment))]
    public virtual Assignment Assignment { get; set; } = null!;

    [ForeignKey(nameof(IdStudent))]
    public virtual Student Student { get; set; } = null!;
}
