using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SimpleTodo.Web.Data;
using SimpleTodo.Web.Models;

namespace SimpleTodo.Web.Controllers;

public class TodoItemsController : Controller
{
    private readonly ApplicationDbContext _context;

    public TodoItemsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: TodoItems
    // Show all tasks.
    public async Task<IActionResult> Index()
    {
        var tasks = await _context.TodoItems
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();

        return View(tasks);
    }

    // GET: TodoItems/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: TodoItems/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TodoItem todoItem)
    {
        if (!ModelState.IsValid)
        {
            return View(todoItem);
        }

        todoItem.CreatedAt = DateTime.Now;
        _context.Add(todoItem);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Task added successfully.";
        return RedirectToAction(nameof(Index));
    }

    // GET: TodoItems/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var todoItem = await _context.TodoItems.FindAsync(id);
        if (todoItem == null)
        {
            return NotFound();
        }

        return View(todoItem);
    }

    // POST: TodoItems/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, TodoItem todoItem)
    {
        if (id != todoItem.Id)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(todoItem);
        }

        try
        {
            _context.Update(todoItem);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Task updated successfully.";
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.TodoItems.AnyAsync(e => e.Id == todoItem.Id))
            {
                return NotFound();
            }

            throw;
        }

        return RedirectToAction(nameof(Index));
    }

    // GET: TodoItems/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var todoItem = await _context.TodoItems
            .FirstOrDefaultAsync(m => m.Id == id);

        if (todoItem == null)
        {
            return NotFound();
        }

        return View(todoItem);
    }

    // POST: TodoItems/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var todoItem = await _context.TodoItems.FindAsync(id);
        if (todoItem != null)
        {
            _context.TodoItems.Remove(todoItem);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Task deleted successfully.";
        }

        return RedirectToAction(nameof(Index));
    }

    // POST: TodoItems/ToggleComplete/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleComplete(int id)
    {
        var todoItem = await _context.TodoItems.FindAsync(id);
        if (todoItem == null)
        {
            return NotFound();
        }

        todoItem.IsCompleted = !todoItem.IsCompleted;
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = todoItem.IsCompleted
            ? "Task marked as completed."
            : "Task marked as not completed.";

        return RedirectToAction(nameof(Index));
    }
}
