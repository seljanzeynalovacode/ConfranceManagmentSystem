using ConfranceeMSApp.BLL.DTOs;

namespace ConfranceeMSApp.BLL.Services.Interfaces;

public interface IEventService
{
    Task<IEnumerable<EventDto>> GetAllAsync();
    Task<EventDto> GetByIdAsync(Guid id);
    Task AddAsync(EventDto dto);
    Task UpdateAsync(Guid id, EventDto dto);
    Task DeleteAsync(Guid id);
}
