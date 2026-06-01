using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using DomainTask = Domain.Entities.Task;
using Task = System.Threading.Tasks.Task;

namespace Infrastructure.Services;

public class TaskService
{
    private readonly AppDbContext _context;

    public TaskService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Task> AddTask(DomainTask task)
    {
        _context.Tasks.Add(task);
        await _context.SaveChangesAsync();
        return task;
    }

    public async System.Threading.Tasks.Task<DomainTask?> UpdateTask(int id, DomainTask updatedTask)
    {
        var task = await _context.Tasks.FindAsync(id);
        if (task == null) return null;

        task.Title = updatedTask.Title;
        task.Description = updatedTask.Description;
        task.DueDate = updatedTask.DueDate;
        task.ProjectId = updatedTask.ProjectId;
        task.UserId = updatedTask.UserId;

        await _context.SaveChangesAsync();
        return task;
    }

    public async System.Threading.Tasks.Task<bool> DeleteTask(int id)
    {
        var task = await _context.Tasks.FindAsync(id);
        if (task == null) return false;

        _context.Tasks.Remove(task);
        await _context.SaveChangesAsync();
        return true;
    }

    public async System.Threading.Tasks.Task<DomainTask?> GetTask(int id)
    {
        return await _context.Tasks
            .Include(t => t.Project)
            .Include(t => t.User)
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async System.Threading.Tasks.Task<List<DomainTask>> GetTasksByProject(int projectId)
    {
        return await _context.Tasks
            .Where(t => t.ProjectId == projectId)
            .Include(t => t.User)
            .ToListAsync();
    }

    public async System.Threading.Tasks.Task<List<DomainTask>> GetTasksByUser(int userId)
    {
        return await _context.Tasks
            .Where(t => t.UserId == userId)
            .Include(t => t.Project)
            .ToListAsync();
    }

    public async System.Threading.Tasks.Task<List<DomainTask>> GetTasksDueSoon(int days)
    {
        var now = DateTime.UtcNow;
        var deadline = now.AddDays(days);

        return await _context.Tasks
            .Where(t => t.DueDate >= now && t.DueDate <= deadline)
            .Include(t => t.Project)
            .Include(t => t.User)
            .OrderBy(t => t.DueDate)
            .ToListAsync();
    }
}