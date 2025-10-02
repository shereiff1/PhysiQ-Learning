using System.ComponentModel.DataAnnotations;

namespace GYM.DAL.Entities
{
    public class Topic
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Name { get; set; }

        [Required]
        public Category Category { get; set; }

        public ICollection<Video> Videos { get; set; } = new List<Video>();
    }
}

