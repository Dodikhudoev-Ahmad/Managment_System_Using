using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services
{
    public class TaskAssignmentService
    {
        private readonly AppDbContext _context;

        public TaskAssignmentService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<TaskAssignment> AssignTask(TaskAssignment assignment)
        {
            _context.TaskAssignments.Add(assignment);
            await _context.SaveChangesAsync();
            return assignment;
        }

        public async Task<TaskAssignment?> UpdateAssignment(int id, TaskAssignment updatedAssignment)
        {
            var assignment = await _context.TaskAssignments.FindAsync(id);
            if (assignment == null) return null;

            assignment.TaskId = updatedAssignment.TaskId;
            assignment.UserId = updatedAssignment.UserId;
            assignment.AssignedDate = updatedAssignment.AssignedDate;

            await _context.SaveChangesAsync();
            return assignment;
        }

        public async Task<bool> DeleteAssignment(int id)
        {
            var assignment = await _context.TaskAssignments.FindAsync(id);
            if (assignment == null) return false;

            _context.TaskAssignments.Remove(assignment);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<TaskAssignment?> GetAssignment(int id)
        {
            return await _context.TaskAssignments
                .Include(ta => ta.Task)
                .Include(ta => ta.User)
                .FirstOrDefaultAsync(ta => ta.Id == id);
        }

        public async Task<List<TaskAssignment>> GetAssignmentsByUser(int userId)
        {
            return await _context.TaskAssignments
                .Where(ta => ta.UserId == userId)
                .Include(ta => ta.Task)
                .ToListAsync();
        }

        public async Task<List<TaskAssignment>> GetAssignmentsByTask(int taskId)
        {
            return await _context.TaskAssignments
                .Where(ta => ta.TaskId == taskId)
                .Include(ta => ta.User)
                .ToListAsync();
        }
    }
}