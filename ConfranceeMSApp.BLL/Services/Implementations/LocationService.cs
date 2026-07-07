using AutoMapper;
using ConfranceeMSApp.BLL.DTOs;
using ConfranceeMSApp.BLL.Services.Interfaces;
using ConfranceeMSApp.DAL.Entities;
using ConfranceeMSApp.DAL.Repository;

namespace ConfranceeMSApp.BLL.Services.Implementations;

public class LocationService : ILocationService
{
    private readonly IGenericRepository<Location> _locationRepository;
    private readonly IMapper _mapper;

   public LocationService(IGenericRepository<Location> locationRepository, IMapper mapper)
    {
        _locationRepository = locationRepository;
  _mapper = mapper;
   }

    public async Task AddAsync(LocationDto dto)
    {
     var entity = _mapper.Map<Location>(dto);
 await _locationRepository.AddAsync(entity);
    }

    public async Task DeleteAsync(Guid id)
    {
        await _locationRepository.DeleteAsync(id);
    }

   public async Task<IEnumerable<LocationDto>> GetAllAsync()
    {
        var entities = await _locationRepository.GetAllAsync();
    var dtos = _mapper.Map<IEnumerable<LocationDto>>(entities);
        return dtos;
   }

    public async Task<LocationDto> GetByIdAsync(Guid id)
 {
      var entity = await _locationRepository.GetByIdAsync(id);
      if (entity == null)
  {
      return null;
    }
      var dto = _mapper.Map<LocationDto>(entity);
  return dto;
    }

    public async Task UpdateAsync(Guid id, LocationDto dto)
    {
        var existingEntity = await _locationRepository.GetByIdAsync(id);
   if (existingEntity == null)
     {
  throw new KeyNotFoundException($"Location with id {id} not found.");
     }

        existingEntity.Name = dto.Name;
        existingEntity.Address = dto.Address;
   existingEntity.Capacity = dto.Capacity;

        await _locationRepository.UpdateAsync(id, existingEntity);
    }
}
