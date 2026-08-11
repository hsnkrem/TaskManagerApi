
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using TaskManegerApi.Data;
using TaskManegerApi.Models;

namespace TaskManegerApi.Endpoints;

public static class TaskEndpoints
{
    public static void MapTaskEndpoints(this WebApplication app)
    {
        app.MapGet("/tasks", async (AppDbContext db, ClaimsPrincipal user)=>
        {
            var userIdString = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            int userId = int.Parse(userIdString!);
            var filteredTasks = await db.TaskItems.Where(t => t.UserId == userId).ToListAsync();
            return filteredTasks;
        }).RequireAuthorization();

        app.MapGet("/tasks/{id}", async (AppDbContext db, int id, ClaimsPrincipal user) =>
        {
            var userIdString = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            int userId = int.Parse(userIdString!);

            var task = await db.TaskItems.FindAsync(id);
            if (task is null)
            {
                return Results.NotFound("task not found");
            }

            if (task.UserId != userId)
            {
                return Results.Forbid();
            }

            return Results.Ok(task);
        }).RequireAuthorization();

        app.MapPost("/tasks", async (AppDbContext db, TaskItem newtask, ClaimsPrincipal user) =>
        {
            var userIdString = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            int userId = int.Parse(userIdString!);
            newtask.UserId = userId;
            if (string.IsNullOrWhiteSpace(newtask.Name))
            {
                return Results.BadRequest("name is requierd");
            }
            db.TaskItems.Add(newtask);
            await db.SaveChangesAsync();
            return Results.Created($"/tasks/{newtask.Id}", newtask);
        }).RequireAuthorization();

        app.MapPut("/tasks/{id}", async (AppDbContext db, int id, TaskItem updatedtask, ClaimsPrincipal user) =>
        {
            var userIdString = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            int userId = int.Parse(userIdString!);

            var task = await db.TaskItems.FindAsync(id);
            if (task is null) return Results.NotFound();

            if (task.UserId != userId)
            {
                return Results.Forbid();
            }

            task.Name = updatedtask.Name;
            task.Description = updatedtask.Description;
            task.IsDone = updatedtask.IsDone;

            await db.SaveChangesAsync();
            return Results.Ok(task);
        }).RequireAuthorization();

        app.MapDelete("/tasks/{id}", async (AppDbContext db, int id, ClaimsPrincipal user) =>
        {
            var userIdString = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            int userId = int.Parse(userIdString!);

            var task = await db.TaskItems.FindAsync(id);
            if (task is null) return Results.NotFound();

            if (task.UserId != userId)
            {
                return Results.Forbid();
            }

            db.TaskItems.Remove(task);
            await db.SaveChangesAsync();
            return Results.NoContent();
        }).RequireAuthorization();
    }
}