using AutoMapper;
using GYM.BLL.ModelVM.User;
using GYM.BLL.ModelVM.Video;
using GYM.BLL.ModelVM.Topic;
using GYM.DAL.Entities;

namespace GYM.BLL.Mappers
{
    public class DomainProfile : Profile
    {
        public DomainProfile()
        {
            CreateMap<Video, DisplayVideo>()
                .ForMember(dest => dest.FileName, opt => opt.MapFrom(src => Path.GetFileName(src.VideoPath)))
                .ForMember(dest => dest.TopicId, opt => opt.MapFrom(src => src.TopicId))
                .ForMember(dest => dest.TopicName, opt => opt.MapFrom(src => src.Topic.Name))
                .ForMember(dest => dest.Category, opt => opt.MapFrom(src => src.Topic.Category.ToString()));

            CreateMap<CreateTopicVM, Topic>();
            CreateMap<Topic, TopicVM>()
                .ForMember(dest => dest.VideosCount, opt => opt.MapFrom(src => src.Videos.Count));
            
            CreateMap<User, UpdateUserProfile>()
                .ForMember(dest => dest.Password, opt => opt.MapFrom(src => src.PasswordHash)).ReverseMap();
            CreateMap<User, UserProfile>().ReverseMap();
            CreateMap<User, UserPublicInfo>().ReverseMap();
        }
    }
}