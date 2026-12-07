using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Components.Forms;

namespace Studie_.Models;

public class Assignment
{
    public int Id { get; set; }
    public string InstitutionId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Course { get; set; } = string.Empty;
    public DateTime DueDate { get; set; }
    public string Description { get; set; } = string.Empty;

    [NotMapped]
    public bool IsExpanded { get; set; }

    [NotMapped]
    public bool IsSubmitted { get; set; }

    [NotMapped]
    public bool NotificationSent { get; set; }

    [NotMapped]
    public string SubmissionDescription { get; set; } = string.Empty;

    [NotMapped]
    public AssignmentSubmission? CurrentSubmission { get; set; }

    [NotMapped]
    public List<IBrowserFile> SelectedFiles { get; } = [];
}
