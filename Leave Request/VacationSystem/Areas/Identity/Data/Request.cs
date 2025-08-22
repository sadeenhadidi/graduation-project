namespace VacationSystem.Areas.Identity.Data
{
    public class Request
    {
        public int Id { get; set; }
        public string Reason { get; set; }
        public DateOnly? StartDate { get; set; }
        public DateOnly? EndDate { get; set; }
        public Status Status { get; set; } = Status.Pending;
        public string? UserId { get; set; }

        public ApplicationUser? ApplicationUser { get; set; }

        public TimeOnly? StartTime { get; set; }
        public TimeOnly? EndTime { get; set; }
        public string? OtherReason { get; set; }


    }
    public enum Status
    {
        Pending, Approved, Rejected
    }
}
