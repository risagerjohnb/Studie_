namespace Studie_.Models;

public class Assignment
{
    public int Id { get; set; }
    public string InstitutionId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Course { get; set; } = string.Empty;
    public DateTime DueDate { get; set; }
    public string Description { get; set; } = string.Empty;
}
