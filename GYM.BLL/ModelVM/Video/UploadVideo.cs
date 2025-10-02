using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace GYM.BLL.ModelVM.Video
{
    public class UploadVideo
    {
        [Required(ErrorMessage = "Please select a video file")]
        [Display(Name = "Video File")]
        public IFormFile Video { get; set; }

        [Required(ErrorMessage = "Please select a topic")]
        [Display(Name = "Topic")]
        public int TopicId { get; set; }
    }
}