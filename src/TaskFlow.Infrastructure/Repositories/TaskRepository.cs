using Microsoft.EntityFrameworkCore;
using TaskFlow.Application.Interfaces;
using TaskFlow.Domain.Entities;
using TaskFlow.Infrastructure.Data;

namespace TaskFlow.Infrastructure.Repositories;

public class TaskRepository : Repository<TaskItem>, ITaskRepository
{
    public TaskRepository(AppDbContext context) : base(context) { }

    public async Task<IEnumerable<TaskItem>> GetByProjectIdAsync(Guid projectId)
    => await _context.TaskItems
        .Where(t => t.ProjectId == projectId)
        .ToListAsync();

    public async Task<IEnumerable<TaskItem>> GetByAssigneeIdAsync(Guid userId)
        => await _context.TaskItems
            .Where(t => t.AssigneeId == userId)
            .ToListAsync();
}