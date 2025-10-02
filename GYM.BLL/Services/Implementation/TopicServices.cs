using AutoMapper;
using AutoMapper.QueryableExtensions;
using GYM.BLL.ModelVM.Topic;
using GYM.BLL.Services.Abstraction;
using GYM.DAL.Entities;
using GYM.DAL.Repository.Abstraction;

namespace GYM.BLL.Services.Implementation;

public class TopicServices : ITopicServices
{
    private readonly IMapper _mapper;
    private readonly ITopicRepo _topicRepo;

    public TopicServices(IMapper mapper, ITopicRepo topicRepo)
    {
        _mapper = mapper;
        _topicRepo = topicRepo;
    }

    public async Task<IEnumerable<TopicVM>> GetAll()
    {
        var topics = await _topicRepo.GetAll();
        return _mapper.Map<IEnumerable<TopicVM>>(topics);
    }

    public async Task<IEnumerable<TopicVM>> GetByCategory(Category category)
    {
        var topics = await _topicRepo.GetByCategory(category);
        return _mapper.Map<IEnumerable<TopicVM>>(topics);
    }

    public async Task<(bool Success, string Message)> Create(CreateTopicVM model)
    {
        var entity = _mapper.Map<Topic>(model);
        var result = await _topicRepo.Add(entity);
        return (result.Success, result.Message);
    }
}

