using AvatarDemo.Entities;
using AvatarDemo.Models.Dtos;

namespace AvatarDemo.Mapper
{
    public static class AppMapper
    {
        public static SkillDto SkillToDto(Skill model)
        {
            return new SkillDto
            {
                Id = model.Id,
                Name = model.Name,
                Description = model.Description
            };
        }

        public static Skill SkillToEntity(SkillDto model)
        {
            return new Skill
            {
                Id = model.Id ?? 0,
                Name = model.Name,
                Description = model.Description,
                CreatedBy = model.CreatedBy,
                CreatedAt = DateTime.UtcNow.AddHours(8),
                UpdatedBy = model.CreatedBy,
                UpdatedAt = DateTime.UtcNow.AddHours(8)
            };
        }

        public static List<SkillDto> SkillToDtos(List<Skill> model)
        {
            return model.Select(skill => new SkillDto
            {
                Id = skill.Id,
                Name = skill.Name,
                Description = skill.Description
            }).ToList();
        }
    }
}
