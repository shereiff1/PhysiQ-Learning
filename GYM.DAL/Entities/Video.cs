using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GYM.DAL.Entities;

public class Video
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    public string VideoPath { get; set; }
    
    public DateTime UploadedOn { get; set; }

    [Required]
    public int TopicId { get; set; }

    [ForeignKey(nameof(TopicId))]
    public Topic Topic { get; set; }
}