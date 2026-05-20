using AutoMapper;
using Exam.App.Domain;
using Exam.App.Domain.Repositories;
using Exam.App.Services.Dtos;

namespace Exam.App.Services
{
    public class SkillService : ISkillService
    {
        private readonly ISkillRepository _skillRepository;
        private readonly IMapper _mapper;

        public SkillService(ISkillRepository skillRepository, IMapper mapper)
        {
            _skillRepository = skillRepository;
            _mapper = mapper;
        }

        public async Task<List<SkillsDto>> GetAllAsync()
        {
            List<Skill> skills = await _skillRepository.GetAllAsync();
            return skills.Select(_mapper.Map<SkillsDto>).ToList();
        }
    }
}
