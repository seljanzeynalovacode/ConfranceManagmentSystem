using ConfranceeMSApp.BLL.DTOs;

namespace ConfranceeMSApp.BLL.Services.Interfaces;

public interface ILocationService
{
    Task<IEnumerable<LocationDto>> GetAllAsync();
    Task<LocationDto> GetByIdAsync(Guid id);
    Task AddAsync(LocationDto dto);
    Task UpdateAsync(Guid id, LocationDto dto);
    Task DeleteAsync(Guid id);
}
