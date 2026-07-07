using ConfranceeMSApp.BLL.DTOs;

namespace ConfranceeMSApp.BLL.Services.Interfaces;

public interface IOrganizerService
{
    Task<IEnumerable<OrganizerDto>> GetAllAsync();
    Task<OrganizerDto> GetByIdAsync(Guid id);
    Task AddAsync(OrganizerDto dto);
    Task UpdateAsync(Guid id, OrganizerDto dto);
    Task DeleteAsync(Guid id);
}
