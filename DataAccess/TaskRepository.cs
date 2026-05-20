using System.Collections.Generic;
using System.Linq;
using NTierTodoApp.Models;

namespace NTierTodoApp.DataAccess
{
    public class TaskRepository
    {
        // محاكاة قاعدة البيانات باستخدام قائمة في الذاكرة
        private List<TaskItem> tasks = new List<TaskItem>
        {
            new TaskItem { Id = 1, Title = "مهمة أولى", IsComplete = false },
            new TaskItem { Id = 2, Title = "مهمة ثانية", IsComplete = false }
        };

        // جلب جميع المهام
        public List<TaskItem> GetAll() => tasks;

        // إضافة مهمة جديدة
        public void Add(TaskItem task)
        {
            tasks.Add(task);
        }

        // جلب مهمة محددة عبر الرقم المعرف
        public TaskItem GetById(int id)
        {
            return tasks.FirstOrDefault(t => t.Id == id);
        }

        // حذف مهمة (وظيفة مطلوبة منك لإكمالها لاحقاً)
        public void Delete(int id)
        {
            // TODO: ابحث عن المهمة باستخدام الـ id
            // TODO: إذا كانت المهمة موجودة قم بإزالتها من القائمة
        }
    }
}