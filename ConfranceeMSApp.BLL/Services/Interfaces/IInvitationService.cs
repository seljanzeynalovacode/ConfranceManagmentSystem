using ConfranceeMSApp.BLL.DTOs;

namespace ConfranceeMSApp.BLL.Services.Interfaces;

public interface IInvitationService
{
    Task<IEnumerable<InvitationDto>> GetAllAsync();
    Task<InvitationDto> GetByIdAsync(Guid id);
 Task AddAsync(InvitationDto dto);
    Task UpdateAsync(Guid id, InvitationDto dto);
    Task DeleteAsync(Guid id);
}
