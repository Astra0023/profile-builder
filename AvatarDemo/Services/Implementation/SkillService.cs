using AvatarDemo.Entities;
using AvatarDemo.Mapper;
using AvatarDemo.Models.Dtos;
using AvatarDemo.Repositories.Interfaces;
using AvatarDemo.Services.Interfaces;

namespace AvatarDemo.Services.Implementation
{
    public class SkillService : ISkillService
    {
        private readonly IRepository<Skill> _skillRepository;
        public SkillService(IRepository<Skill> skillRepository) 
        {
            _skillRepository = skillRepository;
        }

        public async Task<SkillDto> AddSkill(SkillDto model)
        {
            try
            {
                SkillDto result = new();
                var newSkill = AppMapper.SkillToEntity(model);
                var response = await _skillRepository.AddAsync(newSkill);
                return await GetSkillById(response.Id);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }

        public async Task<List<SkillDto>> GetAllSkills()
        {
            try
            {
                var response = await _skillRepository.GetAllAsync();
                var result = AppMapper.SkillToDtos(response);
                return result;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }

        public async Task<SkillDto> GetSkillById(int id)
        {
            try
            {
                var response = await _skillRepository.GetByIdAsync(id);
                var result = AppMapper.SkillToDto(response);
                return result;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }

        public async Task<SkillDto> UpdateSkill(SkillDto model)
        {
            try
            {
                var existingSkill = await _skillRepository.GetByIdAsync(model.Id);

                if (existingSkill == null)
                    throw new Exception("Skill not found");

                existingSkill.Name = model.Name;
                existingSkill.Description = model.Description;
                existingSkill.UpdatedAt = DateTime.UtcNow.AddHours(8);
                existingSkill.UpdatedBy = model.CreatedBy;

                await _skillRepository.UpdateAsync(existingSkill);

                return await GetSkillById(existingSkill.Id);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }

        public async Task<bool> IsValidName(string name, int? id = 0)
        {
            try
            {
                var allSkills = await _skillRepository.GetAllAsync();

                if (allSkills == null || !allSkills.Any())
                    return false;

                if (id != 0 || id != null)
                    allSkills = allSkills.Where(x => x.Id != id).ToList();

                bool exists = allSkills.Any(s => string.Equals(s.Name, name, StringComparison.OrdinalIgnoreCase));
                return exists;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error checking skill name: {ex.Message}", ex);
            }
        }

        public async Task DeleteSkill(SkillDto model)
        {
            try
            {
                var existingSkill = await _skillRepository.GetByIdAsync(model.Id);

                if (existingSkill == null)
                    throw new Exception("Skill not found");

                await _skillRepository.DeleteAsync(existingSkill);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }
    }
}
