using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services
{
    public class ProjectService : IProjectService
    {
        private readonly AppDbContext _context;

        public ProjectService(AppDbContext context,ILogger logger)
        {
            _context = context;
        }
        
        public async Task<Project> AddProject(Project project,User user)
        {
            _context.Projects.Add(project);
            await _context.SaveChangesAsync();
            return project;
        }
        
        public async Task<Project?> UpdateProject(int id, Project updatedProject)
        {
            var project = await _context.Projects.FindAsync(id);
            if (project == null)
                return null;
            
            project.Name = updatedProject.Name;
            project.Description = updatedProject.Description;
            project.StartDate = updatedProject.StartDate;
            project.EndDate = updatedProject.EndDate;

            await _context.SaveChangesAsync();
            return project;
        }

        public async Task<bool> DeleteProject(int id)
        {
            var project = await _context.Projects.FindAsync(id);
            if (project == null) return false;

            _context.Projects.Remove(project);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<Project?> GetProject(int id)
        {
            return await _context.Projects
                .Include(p => p.Tasks)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<List<Project>> GetProjectsWithMostTasks()
        {
            return await _context.Projects
                .Include(p => p.Tasks)
                .OrderByDescending(p => p.Tasks.Count)
                .ToListAsync();
        }
    }
}