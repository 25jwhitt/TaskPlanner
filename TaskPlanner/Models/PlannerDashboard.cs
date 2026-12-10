namespace TaskPlanner.Models;

public class PlannerDashboard
{
    public int Total { get; set; }

    public int Completed { get; set; }

    public int Incomplete { get; set; }

    public int Overdue { get; set; }

    public List<PlannerTask> ActiveTasks { get; set; } = new();

    public List<PlannerTask> Upcoming { get; set; } = new();

    public List<PlannerTask> Important { get; set; } = new();
}