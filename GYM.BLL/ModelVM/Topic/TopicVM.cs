using GYM.DAL.Entities;
using System.ComponentModel.DataAnnotations;

namespace GYM.BLL.ModelVM.Topic
{
    public class TopicVM
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public Category Category { get; set; }
        public int VideosCount { get; set; }
    }
}


