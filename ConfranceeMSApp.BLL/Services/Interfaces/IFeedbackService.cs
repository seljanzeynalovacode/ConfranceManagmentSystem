using ConfranceeMSApp.BLL.DTOs;

namespace ConfranceeMSApp.BLL.Services.Interfaces;

public interface IFeedbackService
{
Task<IEnumerable<FeedbackDto>> GetAllAsync();
    Task<FeedbackDto> GetByIdAsync(Guid id);
    Task AddAsync(FeedbackDto dto);
    Task UpdateAsync(Guid id, FeedbackDto dto);
  Task DeleteAsync(Guid id);
}
