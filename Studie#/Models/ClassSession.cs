namespace Studie_.Models
{
    public class ClassSession
    {
        public int Id { get; set; }
        public string InstitutionId { get; set; } = string.Empty;
        public int DayOfWeek { get; set; }
        public string TimeRange { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public string Educator { get; set; } = string.Empty;
        public string Room { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
    }
}
