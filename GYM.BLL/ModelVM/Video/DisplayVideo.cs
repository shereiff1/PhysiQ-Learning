using Microsoft.AspNetCore.Http;

namespace GYM.BLL.ModelVM.Video;

public class DisplayVideo
{
    public string VideoPath { get; set; }
    public DateTime UploadedOn { get; set; }
    public string FileName { get; set; }
    public int TopicId { get; set; }
    public string TopicName { get; set; }
    public string Category { get; set; }
}