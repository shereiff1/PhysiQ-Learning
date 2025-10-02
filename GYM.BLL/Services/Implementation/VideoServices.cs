using AutoMapper;
using GYM.BLL.ModelVM.Video;
using GYM.BLL.Services.Abstraction;
using GYM.DAL.Repository.Abstraction;
using GYM.DAL.Entities;
using GYM.BLL.Helpers.UploadFile;

namespace GYM.BLL.Services.Implementation;

public class VideoServices : IVideoServices
{
    private readonly IMapper _mapper;
    private readonly IVideoRepo _videoRepo;

    public VideoServices(IMapper mapper, IVideoRepo videoRepo)
    {
        _mapper = mapper;
        _videoRepo = videoRepo;
    }

    public async Task<IEnumerable<DisplayVideo>> GetAllVideos()
    {
        var videos = await _videoRepo.GetAll(); 
        var displayVideos = _mapper.Map<IEnumerable<DisplayVideo>>(videos);
        return displayVideos;
    }

    public async Task<(bool Success, string Message)> AddVideo(UploadVideo uploadVideo)
    {
        try
        {
            if (uploadVideo.Video == null || uploadVideo.Video.Length == 0)
            {
                return (false, "Please select a valid video file");
            }

            // Validate file type
            var allowedExtensions = new[] { ".mp4", ".avi", ".mov", ".wmv", ".flv", ".webm" };
            var fileExtension = Path.GetExtension(uploadVideo.Video.FileName).ToLowerInvariant();
            
            if (!allowedExtensions.Contains(fileExtension))
            {
                return (false, "Only video files are allowed (mp4, avi, mov, wmv, flv, webm)");
            }

            // Use your Upload helper to save the file
            var fileName = await Upload.UploadFileAsync("uploads/videos", uploadVideo.Video);
            
            // Check if upload was successful (your helper returns exception message on failure)
            if (fileName.Contains("Exception") || fileName.Contains("Error"))
            {
                return (false, $"File upload failed: {fileName}");
            }

            // Create video entity
            var video = new Video
            {
                VideoPath = $"uploads/videos/{fileName}",
                UploadedOn = DateTime.Now,
                TopicId = uploadVideo.TopicId
            };

            // Save to database
            var result = await _videoRepo.Add(video);
            
            if (result.Success)
            {
                return (true, "Video uploaded successfully");
            }
            else
            {
                // Delete file if database save failed using your helper
                Upload.RemoveFile("uploads/videos", fileName);
                return (false, result.Message);
            }
        }
        catch (Exception ex)
        {
            return (false, $"An error occurred: {ex.Message}");
        }
    }

    public async Task<IEnumerable<DisplayVideo>> GetByTopic(int topicId)
    {
        var videos = await _videoRepo.GetByTopicId(topicId);
        return _mapper.Map<IEnumerable<DisplayVideo>>(videos);
    }
}