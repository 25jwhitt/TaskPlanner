using Microsoft.EntityFrameworkCore;
using TaskPlanner.Data;
using TaskPlanner.Models;
namespace TaskPlanner.Services;

public class PlannerService
{
    private readonly PlannerDbContext db;

    public PlannerService(PlannerDbContext db)
    {
        this.db = db;
    }

    public async Task<List<PlannerTask>> ListAsync()
    {
        return await db.PlannerTasks
            .AsNoTracking()
            .OrderBy(t => t.IsCompleted)
            .ThenByDescending(t => t.Priority)
            .ThenBy(t => t.DueDate == null)
            .ThenBy(t => t.DueDate)
            .ThenBy(t => t.Id)
            .ToListAsync();
    }
}