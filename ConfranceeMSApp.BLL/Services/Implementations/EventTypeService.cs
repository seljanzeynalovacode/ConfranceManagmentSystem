using AutoMapper;
using ConfranceeMSApp.BLL.DTOs;
using ConfranceeMSApp.BLL.Services.Interfaces;
using ConfranceeMSApp.DAL.Entities;
using ConfranceeMSApp.DAL.Repository;

namespace ConfranceeMSApp.BLL.Services.Implementations;

public class EventTypeService : IEventTypeService
{
    private readonly IGenericRepository<EventType> _eventTypeRepository;
    private readonly IMapper _mapper;

    public EventTypeService(IGenericRepository<EventType> eventTypeRepository, IMapper mapper)
    {
        _eventTypeRepository = eventTypeRepository;
        _mapper = mapper;
    }

    public async Task AddAsync(EventTypeDto dto)
    {
        var entity = _mapper.Map<EventType>(dto);
        await _eventTypeRepository.AddAsync(entity);
    }

    public async Task DeleteAsync(Guid id)
    {
        await _eventTypeRepository.DeleteAsync(id);
    }

    public async Task<IEnumerable<EventTypeDto>> GetAllAsync()
    {
        var entities = await _eventTypeRepository.GetAllAsync();
        var dtos = _mapper.Map<IEnumerable<EventTypeDto>>(entities);
        return dtos;
    }

    public async Task<EventTypeDto> GetByIdAsync(Guid id)
    {
        var entity = await _eventTypeRepository.GetByIdAsync(id);
        if (entity == null)
        {
            return null;
        }
        var dto = _mapper.Map<EventTypeDto>(entity);
        return dto;
    }

    public async Task UpdateAsync(Guid id, EventTypeDto dto)
    {
        var existingEntity = await _eventTypeRepository.GetByIdAsync(id);
        if (existingEntity == null)
        {
            throw new KeyNotFoundException($"EventType with id {id} not found.");
        }

        existingEntity.Name = dto.Name;
        existingEntity.Description = dto.Description;

        await _eventTypeRepository.UpdateAsync(id, existingEntity);
    }
}
