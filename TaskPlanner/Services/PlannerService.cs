using Microsoft.EntityFrameworkCore;
using TaskPlanner.Data;
using TaskPlanner.Models;

namespace TaskPlanner.Services;

public class PlannerService
{
    private readonly PlannerDbContext _context;

    public PlannerService(PlannerDbContext context)
    {
        _context = context;
    }

    public async Task<List<PlannerTask>> ListAsync()
    {
        return await _context.PlannerTasks
            .AsNoTracking()
            .OrderBy(t => t.IsCompleted)
            .ThenByDescending(t => t.Priority)
            .ThenBy(t => t.DueDate == null)
            .ThenBy(t => t.DueDate)
            .ThenBy(t => t.Id)
            .ToListAsync();
    }

    public async Task<PlannerTask?> GetAsync(int id)
    {
        return await _context.PlannerTasks
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task CreateAsync(TaskInput input)
    {
        var task = new PlannerTask
        {
            Title = input.Title.Trim(),
            Description = input.Description?.Trim(),
            DueDate = input.DueDate,
            Priority = input.Priority,
            IsCompleted = false
        };

        _context.PlannerTasks.Add(task);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> UpdateAsync(int id, TaskInput input)
    {
        var task = await _context.PlannerTasks.FindAsync(id);

        if (task == null)
            return false;

        task.Title = input.Title.Trim();
        task.Description = input.Description?.Trim();
        task.DueDate = input.DueDate;
        task.Priority = input.Priority;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ToggleAsync(int id)
    {
        var task = await _context.PlannerTasks.FindAsync(id);

        if (task == null)
            return false;

        task.IsCompleted = !task.IsCompleted;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var task = await _context.PlannerTasks.FindAsync(id);

        if (task == null)
            return false;

        _context.PlannerTasks.Remove(task);
        await _context.SaveChangesAsync();

        return true;
    }
}