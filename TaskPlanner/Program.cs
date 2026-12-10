using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using TaskPlanner.Data;
using TaskPlanner.Services;

var builder = WebApplication.CreateBuilder(args);

var connection = new SqliteConnectionStringBuilder(
    builder.Configuration.GetConnectionString("DefaultConnection"));

connection.DataSource = Path.GetFullPath(
    connection.DataSource, builder.Environment.ContentRootPath);

builder.Services.AddDbContext<PlannerDbContext>(options =>
    options.UseSqlite(connection.ConnectionString));

builder.Services.AddScoped<PlannerService>();

builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
});

var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var database = scope.ServiceProvider
        .GetRequiredService<PlannerDbContext>();

    database.Database.Migrate();
}
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();
app.UseRouting();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapGet("/api/status", async (PlannerService planner) =>
{
    var tasks = await planner.ListAsync();

    return Results.Ok(new
    {
        total = tasks.Count,
        completed = tasks.Count(t => t.IsCompleted),
        incomplete = tasks.Count(t => !t.IsCompleted)
    });
});
app.Run();