using Domain.Entities;

namespace Infrastructure.Interfaces;

public interface IProjectService
{
    public Task<Project> AddProject(Project project, User user);
    public Task<Project?> UpdateProject(int id, Project updatedProject);
    public Task<bool> DeleteProject(int id);
    public Task<Project?> GetProject(int id);
    public Task<List<Project>> GetProjectsWithMostTasks();
}