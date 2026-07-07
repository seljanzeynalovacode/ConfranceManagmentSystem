using AutoMapper;
using ConfranceeMSApp.BLL.DTOs;
using ConfranceeMSApp.BLL.Services.Interfaces;
using ConfranceeMSApp.DAL.Entities;
using ConfranceeMSApp.DAL.Repository;

namespace ConfranceeMSApp.BLL.Services.Implementations;

public class NotificationService : INotificationService
{
    private readonly IGenericRepository<Notification> _notificationRepository;
 private readonly IMapper _mapper;

    public NotificationService(IGenericRepository<Notification> notificationRepository, IMapper mapper)
   {
 _notificationRepository = notificationRepository;
     _mapper = mapper;
  }

    public async Task AddAsync(NotificationDto dto)
    {
  var entity = _mapper.Map<Notification>(dto);
   await _notificationRepository.AddAsync(entity);
    }

   public async Task DeleteAsync(Guid id)
 {
      await _notificationRepository.DeleteAsync(id);
  }

    public async Task<IEnumerable<NotificationDto>> GetAllAsync()
    {
    var entities = await _notificationRepository.GetAllAsync();
      var dtos = _mapper.Map<IEnumerable<NotificationDto>>(entities);
 return dtos;
   }

    public async Task<NotificationDto> GetByIdAsync(Guid id)
   {
  var entity = await _notificationRepository.GetByIdAsync(id);
      if (entity == null)
    {
    return null;
    }
    var dto = _mapper.Map<NotificationDto>(entity);
  return dto;
    }

    public async Task UpdateAsync(Guid id, NotificationDto dto)
    {
        var entity = _mapper.Map<Notification>(dto);
        await _notificationRepository.UpdateAsync(id, entity);

    }
}
