using ConfranceeMSApp.BLL.DTOs;

namespace ConfranceeMSApp.BLL.Services.Interfaces;

public interface IPersonService
{
    Task<IEnumerable<PersonDto>> GetAllAsync();
    Task<PersonDto> GetByIdAsync(Guid id);
    Task AddAsync(PersonDto dto);
    Task UpdateAsync(Guid id, PersonDto dto);
    Task DeleteAsync(Guid id);
}
