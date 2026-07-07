using ConfranceeMSApp.BLL.DTOs;

namespace ConfranceeMSApp.BLL.Services.Interfaces;

public interface IParticipationService
{
    Task<IEnumerable<ParticipationDto>> GetAllAsync();
    Task<ParticipationDto> GetByIdAsync(Guid id);
    Task AddAsync(ParticipationDto dto);
 Task UpdateAsync(Guid id, ParticipationDto dto);
    Task DeleteAsync(Guid id);
}
