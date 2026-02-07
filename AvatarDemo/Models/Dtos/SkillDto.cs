using System.ComponentModel.DataAnnotations;

namespace AvatarDemo.Models.Dtos
{
    public class SkillDto
    {
        public int? Id { get; set; }
        [Required]
        public string Name { get; set; }
        public string Description { get; set; }
        public string CreatedBy { get; set; } = "tambajhoncarlos3@gmail.com";
    }
}
