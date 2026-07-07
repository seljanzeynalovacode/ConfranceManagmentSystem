using ConfranceeMSApp.BLL.DTOs;

namespace ConfranceeMSApp.BLL.Services.Interfaces;

public interface IEventTypeService
{
    Task<IEnumerable<EventTypeDto>> GetAllAsync();
    Task<EventTypeDto> GetByIdAsync(Guid id);
    Task AddAsync(EventTypeDto dto);
    Task UpdateAsync(Guid id, EventTypeDto dto);
    Task DeleteAsync(Guid id);
}
