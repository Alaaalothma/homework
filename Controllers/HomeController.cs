using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using TodoApp.Models;

namespace TodoApp.Controllers
{
    public class HomeController : Controller
    {
        // قائمة محاكاة لقاعدة البيانات في الذاكرة
        private static List<TaskItem> tasks = new List<TaskItem>
        {
            new TaskItem { Id = 1, Title = "تدرب على MVC Design Pattern", IsComplete = false },
            new TaskItem { Id = 2, Title = "تدرب على N-tier Architecture", IsComplete = false },
            new TaskItem { Id = 3, Title = "تدرب على استخدام git", IsComplete = false }
        };

        public IActionResult Index()
        {
            return View(tasks);
        }

        [HttpPost]
        public IActionResult AddTask(string title)
        {
            if (!string.IsNullOrEmpty(title))
            {
                int newId = tasks.Any() ? tasks.Max(t => t.Id) + 1 : 1;
                tasks.Add(new TaskItem { Id = newId, Title = title, IsComplete = false });
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult CompleteTodo(int id)
        {
            var task = tasks.FirstOrDefault(t => t.Id == id);
            if (task != null)
            {
                task.IsComplete = true;
            }
            return RedirectToAction("Index");
        }

        // الكود المصحح لاستقبال التعديل وحفظه فوراً
        [HttpPost]
        public IActionResult EditTask(int id, string title)
        {
            var task = tasks.FirstOrDefault(t => t.Id == id);
            if (task != null && !string.IsNullOrEmpty(title))
            {
                task.Title = title; // تحديث النص داخل القائمة
            }
            return RedirectToAction("Index");
        }
    }
}


