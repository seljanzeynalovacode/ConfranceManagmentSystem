using ConfranceeMSApp.BLL.DTOs;

namespace ConfranceeMSApp.BLL.Services.Interfaces;

public interface INotificationService
{
  Task<IEnumerable<NotificationDto>> GetAllAsync();
  Task<NotificationDto> GetByIdAsync(Guid id);
    Task AddAsync(NotificationDto dto);
    Task UpdateAsync(Guid id, NotificationDto dto);
    Task DeleteAsync(Guid id);
}
