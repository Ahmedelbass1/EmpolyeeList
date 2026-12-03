using EmployeeList.Models;

namespace EmployeeList.ViewModels
{
    public class UserTasksVM
    {
        public List<Cmodel>? Tasks { get; set; }
        public User? User { get; set; }
    }
}
