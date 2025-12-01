using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Asp_Net.Data;
using Asp_Net.Models;
using System.Linq;
using System.Threading.Tasks;

namespace Asp_Net.Controllers
{
    [Authorize] // Esto obliga a iniciar sesión para ver las tareas
    public class TasksController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public TasksController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Tasks
        public async Task<IActionResult> Index(string priorityFilter)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound("Usuario no encontrado");

            // Filtramos las tareas SOLO de este usuario
            var tasks = from t in _context.TaskItems
                        where t.UserId == user.Id
                        select t;

            if (!string.IsNullOrEmpty(priorityFilter))
            {
                tasks = tasks.Where(s => s.Priority == priorityFilter);
            }

            return View(await tasks.ToListAsync());
        }

        // GET: Tasks/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Tasks/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Title,Description,Priority,IsCompleted")] TaskItem taskItem)
        {
            var user = await _userManager.GetUserAsync(User);
            taskItem.UserId = user.Id;

            if (ModelState.IsValid)
            {
                _context.Add(taskItem);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(taskItem);
        }

        // GET: Tasks/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var user = await _userManager.GetUserAsync(User);
            var taskItem = await _context.TaskItems.FirstOrDefaultAsync(m => m.Id == id && m.UserId == user.Id);

            if (taskItem == null) return NotFound();
            return View(taskItem);
        }

        // POST: Tasks/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Description,Priority,IsCompleted,UserId")] TaskItem taskItem)
        {
            if (id != taskItem.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(taskItem);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(taskItem);
        }

        // GET: Tasks/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var user = await _userManager.GetUserAsync(User);
            var taskItem = await _context.TaskItems.FirstOrDefaultAsync(m => m.Id == id && m.UserId == user.Id);

            if (taskItem == null) return NotFound();

            return View(taskItem);
        }

        // POST: Tasks/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var taskItem = await _context.TaskItems.FindAsync(id);
            if (taskItem != null)
            {
                _context.TaskItems.Remove(taskItem);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}