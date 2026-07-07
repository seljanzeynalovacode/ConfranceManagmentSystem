using AutoMapper;
using ConfranceeMSApp.BLL.DTOs;
using ConfranceeMSApp.BLL.Services.Interfaces;
using ConfranceeMSApp.DAL.Entities;
using ConfranceeMSApp.DAL.Repository;

namespace ConfranceeMSApp.BLL.Services.Implementations;

public class EventService : IEventService
{
    private readonly IGenericRepository<Event> _eventRepository;
    private readonly IMapper _mapper;

    public EventService(IGenericRepository<Event> eventRepository, IMapper mapper)
  {
     _eventRepository = eventRepository;
        _mapper = mapper;
    }

    public async Task AddAsync(EventDto dto)
    {
   var entity = _mapper.Map<Event>(dto);
        await _eventRepository.AddAsync(entity);
    }

    public async Task DeleteAsync(Guid id)
    {
      await _eventRepository.DeleteAsync(id);
  }

    public async Task<IEnumerable<EventDto>> GetAllAsync()
    {
        var entities = await _eventRepository.GetAllAsync();
        var dtos = _mapper.Map<IEnumerable<EventDto>>(entities);
        return dtos;
    }

   public async Task<EventDto> GetByIdAsync(Guid id)
    {
        var entity = await _eventRepository.GetByIdAsync(id);
        if (entity == null)
     {
     return null;
        }
        var dto = _mapper.Map<EventDto>(entity);
   return dto;
    }

    public async Task UpdateAsync(Guid id, EventDto dto)
    {
        var entity = _mapper.Map<Event>(dto);
        await _eventRepository.UpdateAsync(id, entity);

    }
}
