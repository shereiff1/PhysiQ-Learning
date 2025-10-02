using GYM.DAL.Database;
using GYM.DAL.Entities;
using GYM.DAL.Repository.Abstraction;
using Microsoft.EntityFrameworkCore;

namespace GYM.DAL.Repository.Implementation;

public class TopicRepo : ITopicRepo
{
    private readonly GYMDbContext _context;

    public TopicRepo(GYMDbContext context)
    {
        _context = context;
    }

    public async Task<Topic?> GetById(int id)
    {
        return await _context.Topics.Include(t => t.Videos).FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<IEnumerable<Topic>> GetAll()
    {
        return await _context.Topics.AsNoTracking().ToListAsync();
    }

    public async Task<IEnumerable<Topic>> GetByCategory(Category category)
    {
        return await _context.Topics.AsNoTracking().Where(t => t.Category == category).ToListAsync();
    }

    public async Task<(string Message, bool Success)> Add(Topic topic)
    {
        try
        {
            await _context.Topics.AddAsync(topic);
            await _context.SaveChangesAsync();
            return ("Topic added successfully", true);
        }
        catch (Exception ex)
        {
            return (ex.Message, false);
        }
    }
}

