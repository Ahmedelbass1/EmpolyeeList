namespace EmployeeList.Models
{
    public class Cmodel
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? FileUrl { get; set; }
        public DateTime DeadLine { get; set; }
        public int? UserId { get; set; }
    }
}
