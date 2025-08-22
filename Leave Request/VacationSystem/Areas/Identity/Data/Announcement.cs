namespace VacationSystem.Areas.Identity.Data
{
    public class Announcement
    {
        public int Id { get; set; }
        public  string Title { get; set; }
        public string Description { get; set; }
        public string? UserId { get; set; }

        public ApplicationUser? ApplicationUser { get; set; }


    }
}
