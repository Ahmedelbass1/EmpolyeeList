using Microsoft.AspNetCore.Mvc;
using EmployeeList.Data_Access;
using EmployeeList.Models;

namespace EmployeeList.Controllers
{
    public class UserController : Controller
    {
        private readonly AppDbContext _dbContext = new AppDbContext();

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Create()
        {
            var users = _dbContext.Users
                .OrderBy(u => u.Name)
                .ToList();

            return View(users);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(int UserId)
        {
            var user = _dbContext.Users.Find(UserId);

            if (user == null)
            {
                ModelState.AddModelError("", "Please select a valid employee.");

                var users = _dbContext.Users
                    .OrderBy(u => u.Name)
                    .ToList();

                return View(users);
            }

            return RedirectToAction("Index", "Task", new { userId = user.Id });
        }
    }
}