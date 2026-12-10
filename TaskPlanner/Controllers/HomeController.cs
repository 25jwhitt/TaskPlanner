using Microsoft.AspNetCore.Mvc;
using TaskPlanner.Models;
using TaskPlanner.Services;

namespace TaskPlanner.Controllers;

public class HomeController : Controller
{
    private readonly PlannerService _planner;

    public HomeController(PlannerService planner)
    {
        _planner = planner;
    }

    public async Task<IActionResult> Index()
    {
        var tasks = await _planner.ListAsync();

        var today = DateOnly.FromDateTime(DateTime.Today);
        var nextWeek = today.AddDays(7);

        var incomplete = tasks
            .Where(t => !t.IsCompleted)
            .ToList();

        // Collect important tasks and approaching deadlines.
        var dashboard = new PlannerDashboard
        {
            Total = tasks.Count,

            Incomplete = incomplete.Count,

            Completed = tasks.Count(t => t.IsCompleted),

            Overdue = incomplete.Count(t =>
                t.DueDate.HasValue &&
                t.DueDate.Value < today),

            Upcoming = incomplete
                .Where(t => t.DueDate.HasValue &&
                            t.DueDate.Value >= today &&
                            t.DueDate.Value <= nextWeek)
                .OrderBy(t => t.DueDate)
                .ToList(),

            Important = incomplete
                .Where(t => t.Priority == Priority.High ||
                           (t.DueDate.HasValue &&
                            t.DueDate.Value < today))
                .ToList()
        };

        return View(dashboard);
    }

    public IActionResult Error()
    {
        return StatusCode(500, "An unexpected error occurred.");
    }
}