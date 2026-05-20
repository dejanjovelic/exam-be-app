using AutoMapper;
using Exam.App.Domain;
using Exam.App.Domain.Repositories;
using Exam.App.Services.Dtos;
using Exam.App.Services.Exceptions;

namespace Exam.App.Services
{
    public class ProjectSkillService : IProjectSkillService
    {
        private readonly IProjectSkillRepository _projectSkillRepository;
        private readonly IProjectRepository _projectRepository;
        private readonly ISkillRepository _skillRepository;
        private readonly IMapper _mapper;

        public ProjectSkillService(IProjectSkillRepository projectSkillRepository, ISkillRepository skillRepository, IProjectRepository projectRepository, IMapper mapper)
        {
            _projectSkillRepository = projectSkillRepository;
            _projectRepository = projectRepository;
            _skillRepository = skillRepository;
            _mapper = mapper;
        }

        public async Task<List<ProjectSkillDto>> GetAllAsync(int projectId)
        {
            CheckProjectExistsOrThrow(projectId);
            List<ProjectSkill> projectSkills = await _projectSkillRepository.GetAllAsync(projectId);
            return projectSkills.Select(_mapper.Map<ProjectSkillDto>).ToList();
        }

        public async Task CreateAsync(int projectId, CreateProjectSkillDto projectSkillDto, string userId)
        {
            Project project = await GetProjectOrThrowAsync(projectSkillDto.ProjectId);
            if (project.Status == ProjectStatus.Draft && project.Status == ProjectStatus.Published) 
            {
                throw new ForbiddenException($"Skills can only be added when project status is Draft or Published.");
            }
            ThrowIfNotOwner(userId, project.UserId);
            CheckSkillExistsOrThrow(projectSkillDto.SkillId);

            ProjectSkill projectSkill = _mapper.Map<ProjectSkill>(projectSkillDto);
            await _projectSkillRepository.CreateAsync(projectSkill);
        }

       

        private async Task<Project> GetProjectOrThrowAsync(int projectId) 
        {
            Project project = await _projectRepository.GetByIdAsync(projectId);
            if (project == null) 
            {
                throw new NotFoundException(projectId);
            }
            return project;
        }

        private async void CheckProjectExistsOrThrow(int projectId)
        {
            bool projectExist = await _projectRepository.ProjectExist(projectId);
            if (!projectExist)
            {
                throw new NotFoundException(projectId);
            }
        }

        private async void CheckSkillExistsOrThrow(int skillId)
        {
            bool skillExist = await _skillRepository.SkillExist(skillId);
            if (!skillExist)
            {
                throw new NotFoundException(skillId);
            }
        }

        private static void ThrowIfNotOwner(string userId, string ownerId)
        {
            if (ownerId != userId)
            {
                throw new ForbiddenException($"User {userId} is not allowed to perform this action on owner {ownerId}");
            }
        }
    }
}
