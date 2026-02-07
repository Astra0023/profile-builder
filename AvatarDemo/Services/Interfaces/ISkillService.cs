using AvatarDemo.Models.Dtos;

namespace AvatarDemo.Services.Interfaces
{
    public interface ISkillService
    {
        Task<List<SkillDto>> GetAllSkills();
        Task<SkillDto> GetSkillById(int id);
        Task<SkillDto> AddSkill(SkillDto model);
        Task<SkillDto> UpdateSkill(SkillDto model);
        Task DeleteSkill(SkillDto model);
        Task<bool> IsValidName(string name, int? id = 0);
    }
}
