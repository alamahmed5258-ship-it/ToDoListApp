using Microsoft.AspNetCore.Mvc;
using ToDoListApp.Data;
using ToDoListApp.Models;
using ToDoListApp.ViewModels;

namespace ToDoListApp.Controllers
{
    public class TodoItemController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TodoItemController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(TodoFilterVM filter)
        {
            var items = _context.TodoItems.AsQueryable();

            if (filter.SearchDeadline != null)
            {
                items = items.Where(t => t.Deadline.Date == filter.SearchDeadline.Value.Date);
                ViewBag.SearchDeadline = filter.SearchDeadline.Value.ToString("yyyy-MM-dd");
            }

            if (filter.CurrentPage < 1)
            {
                filter.CurrentPage = 1;
            }

            ViewBag.TotalPages = Math.Ceiling(items.Count() * 1.0 / 5);
            ViewBag.CurrentPage = filter.CurrentPage;

            items = items.OrderBy(t => t.Deadline).Skip((filter.CurrentPage - 1) * 5).Take(5);

            return View(items.ToList());
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(TodoItem item, IFormFile? file)
        {
            if (ModelState.IsValid)
            {
                if (file != null)
                {
                    item.FilePath = SaveFile(file);
                }

                _context.TodoItems.Add(item);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            return View(item);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var item = _context.TodoItems.Find(id);
            if (item == null)
            {
                return NotFound();
            }

            return View(item);
        }

        [HttpPost]
        public IActionResult Edit(TodoItem item, IFormFile? file)
        {
            var oldItem = _context.TodoItems.Find(item.Id);
            if (oldItem == null)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                oldItem.Title = item.Title;
                oldItem.Description = item.Description;
                oldItem.Deadline = item.Deadline;

                if (file != null)
                {
                    oldItem.FilePath = SaveFile(file);
                }

                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            return View(oldItem);
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var item = _context.TodoItems.Find(id);
            if (item == null)
            {
                return NotFound();
            }

            _context.TodoItems.Remove(item);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        private string SaveFile(IFormFile file)
        {
            string fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);

            string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "files", fileName);

            using (var stream = new FileStream(path, FileMode.Create))
            {
                file.CopyTo(stream);
            }

            return fileName;
        }
    }
}
