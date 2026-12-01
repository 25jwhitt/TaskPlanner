using Microsoft.AspNetCore.Mvc;
using TaskPlanner.Services;
namespace TaskPlanner.Controllers;

public class TasksController : Controller
{
    private readonly PlannerService planner;

    public TasksController(PlannerService planner)
    {
        this.planner = planner;
    }

    public async Task<IActionResult> Index()
    {
        var tasks = await planner.ListAsync();

        return View(tasks);
    }
}