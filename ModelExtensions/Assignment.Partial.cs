namespace Task9.Models;

public partial class Assignment
{
    public bool IsOverdue(DateTime now) => DueDate < now;
}
