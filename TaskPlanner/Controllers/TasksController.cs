using Microsoft.AspNetCore.Mvc;
using TaskPlanner.Models;
using TaskPlanner.Services;
namespace TaskPlanner.Controllers;

public class TasksController : Controller
{
    private readonly PlannerService _planner;

    public TasksController(PlannerService planner)
    {
        _planner = planner;
    }

    public async Task<IActionResult> Index(
        string? search,
        string? status,
        string? priority)
    {
        var tasks = await _planner.ListAsync();

        IEnumerable<PlannerTask> results = tasks;

        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.Trim();

            results = results.Where(t =>
                t.Title.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                (t.Description?.Contains(
                    search,
                    StringComparison.OrdinalIgnoreCase) ?? false));
        }

        if (status == "incomplete")
        {
            results = results.Where(t => !t.IsCompleted);
        }
        else if (status == "completed")
        {
            results = results.Where(t => t.IsCompleted);
        }

        if (Enum.TryParse<Priority>(priority, true, out var selectedPriority)
            && Enum.IsDefined(selectedPriority))
        {
            results = results.Where(t => t.Priority == selectedPriority);
        }

        ViewBag.Search = search;
        ViewBag.Status = status;
        ViewBag.Priority = priority;

        return View(results.ToList());
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new TaskInput());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TaskInput input)
    {
        if (!ModelState.IsValid)
            return View(input);

        await _planner.CreateAsync(input);

        TempData["Notice"] = "Task created.";

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var task = await _planner.GetAsync(id);

        if (task == null)
            return NotFound();

        ViewBag.TaskId = id;

        return View(new TaskInput
        {
            Title = task.Title,
            Description = task.Description,
            DueDate = task.DueDate,
            Priority = task.Priority
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, TaskInput input)
    {
        ViewBag.TaskId = id;

        if (!ModelState.IsValid)
            return View(input);

        if (!await _planner.UpdateAsync(id, input))
            return NotFound();

        TempData["Notice"] = "Task updated.";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Toggle(int id)
    {
        if (!await _planner.ToggleAsync(id))
            return NotFound();

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        if (!await _planner.DeleteAsync(id))
            return NotFound();

        TempData["Notice"] = "Task deleted.";

        return RedirectToAction(nameof(Index));
    }
}