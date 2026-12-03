using Microsoft.AspNetCore.Mvc;
using EmployeeList.Data_Access;
using EmployeeList.Models;
using EmployeeList.ViewModels;

namespace EmployeeList.Controllers
{
    public class TaskController : Controller
    {
        private readonly AppDbContext _dbContext = new();

        public IActionResult Index(int userId)
        {
            var user = _dbContext.Users.Find(userId);

            if (user == null)
                return RedirectToAction("Create", "User");

            var tasks = _dbContext.Tasks
                .Where(t => t.UserId == userId)
                .ToList();

            UserTasksVM vm = new UserTasksVM()
            {
                Tasks = tasks,
                User = user
            };

            return View(vm);
        }

        [HttpGet]
        public IActionResult Create(int userId)
        {
            var user = _dbContext.Users.Find(userId);

            if (user == null)
                return RedirectToAction("Create", "User");

            return View(new Cmodel { UserId = userId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Cmodel task, IFormFile file)
        {
            var user = _dbContext.Users.Find(task.UserId);

            if (user == null)
                return RedirectToAction("Create", "User");

            if (file == null || file.Length == 0)
            {
                ModelState.AddModelError(nameof(file), "Please select a file.");
                return View(task);
            }

            var ex = Path.GetExtension(file.FileName);
            var fileName = Guid.NewGuid().ToString() + ex;

            var uploadDirectory = Path.Combine(
                Directory.GetCurrentDirectory(), "wwwroot", "files");

            Directory.CreateDirectory(uploadDirectory);

            var filePath = Path.Combine(uploadDirectory, fileName);

            using (var stream = System.IO.File.Create(filePath))
            {
                file.CopyTo(stream);
            }

            task.FileUrl = fileName;

            _dbContext.Tasks.Add(task);
            _dbContext.SaveChanges();

            return RedirectToAction("Index", new { userId = task.UserId });
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var task = _dbContext.Tasks.Find(id);

            if (task == null)
                return NotFound();

            return View(task);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Cmodel task, IFormFile? file)
        {
            var existingTask = _dbContext.Tasks.Find(id);

            if (existingTask == null)
                return NotFound();

            existingTask.Title = task.Title;
            existingTask.Description = task.Description;
            existingTask.DeadLine = task.DeadLine;

            if (file != null && file.Length > 0)
            {
                var uploadDirectory = Path.Combine(
                    Directory.GetCurrentDirectory(), "wwwroot", "files");

                Directory.CreateDirectory(uploadDirectory);

                var fileName = Guid.NewGuid().ToString()
                    + Path.GetExtension(file.FileName);

                var filePath = Path.Combine(uploadDirectory, fileName);

                using (var stream = System.IO.File.Create(filePath))
                {
                    file.CopyTo(stream);
                }

                if (!string.IsNullOrEmpty(existingTask.FileUrl))
                {
                    var oldFilePath = Path.Combine(
                        uploadDirectory, existingTask.FileUrl);

                    if (System.IO.File.Exists(oldFilePath))
                        System.IO.File.Delete(oldFilePath);
                }

                existingTask.FileUrl = fileName;
            }

            _dbContext.SaveChanges();

            return RedirectToAction("Index",
                new { userId = existingTask.UserId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var task = _dbContext.Tasks.Find(id);

            if (task == null)
                return NotFound();

            var userId = task.UserId;

            if (!string.IsNullOrEmpty(task.FileUrl))
            {
                var filePath = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot", "files", task.FileUrl);

                if (System.IO.File.Exists(filePath))
                    System.IO.File.Delete(filePath);
            }

            _dbContext.Tasks.Remove(task);
            _dbContext.SaveChanges();

            return RedirectToAction("Index",
                new { userId = userId });
        }
    }
}