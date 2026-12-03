namespace EmployeeList.Models
{
    public class User
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public ICollection<Cmodel> Tasks { get; set; } = new List<Cmodel>();
    }
}
