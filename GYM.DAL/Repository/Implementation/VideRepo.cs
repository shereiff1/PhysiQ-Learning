using GYM.DAL.Database;
using GYM.DAL.Entities;
using GYM.DAL.Repository.Abstraction;
using Microsoft.EntityFrameworkCore;

namespace GYM.DAL.Repository.Implementation;

public class VideoRepo : IVideoRepo
{
    private readonly GYMDbContext _context;

    public VideoRepo(GYMDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Video>> GetAll()
    {
        return await _context.Videos.Include(v => v.Topic).ToListAsync();
    }

    public async Task<(string Message, bool Success)> Add(Video video)
    {
        try
        {
            await _context.Videos.AddAsync(video);
            await _context.SaveChangesAsync();
            return ("Video added successfully", true);
        }
        catch (Exception ex)
        {
            return (ex.Message, false);
        }
    }

    public async Task<IEnumerable<Video>> GetByTopicId(int topicId)
    {
        return await _context.Videos.Where(v => v.TopicId == topicId).ToListAsync();
    }
}