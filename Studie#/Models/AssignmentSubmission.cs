namespace Studie_.Models;

public class AssignmentSubmission
{
    public int Id { get; set; }
    public int AssignmentId { get; set; }
    public Assignment Assignment { get; set; } = null!;
    public string UserId { get; set; } = string.Empty;
    public InstitutionUsers User { get; set; } = null!;
    public DateTime SubmittedAt { get; set; }
    public string Description { get; set; } = string.Empty;
    public List<AssignmentSubmissionFile> Files { get; set; } = [];
}
