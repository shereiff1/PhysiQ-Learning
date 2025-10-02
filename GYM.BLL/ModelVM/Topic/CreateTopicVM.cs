using GYM.DAL.Entities;
using System.ComponentModel.DataAnnotations;

namespace GYM.BLL.ModelVM.Topic
{
    public class CreateTopicVM
    {
        [Required]
        [MaxLength(200)]
        public string Name { get; set; }

        [Required]
        public Category Category { get; set; }
    }
}


