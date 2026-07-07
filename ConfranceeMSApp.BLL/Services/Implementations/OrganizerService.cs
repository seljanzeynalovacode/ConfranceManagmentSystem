using AutoMapper;
using ConfranceeMSApp.BLL.DTOs;
using ConfranceeMSApp.BLL.Services.Interfaces;
using ConfranceeMSApp.DAL.Entities;
using ConfranceeMSApp.DAL.Repository;

namespace ConfranceeMSApp.BLL.Services.Implementations;

public class OrganizerService : IOrganizerService
{
    private readonly IGenericRepository<Organizer> _organizerRepository;
    private readonly IMapper _mapper;

    public OrganizerService(IGenericRepository<Organizer> organizerRepository, IMapper mapper)
  {
  _organizerRepository = organizerRepository;
        _mapper = mapper;
    }

    public async Task AddAsync(OrganizerDto dto)
   {
      var entity = _mapper.Map<Organizer>(dto);
        await _organizerRepository.AddAsync(entity);
   }

 public async Task DeleteAsync(Guid id)
    {
       await _organizerRepository.DeleteAsync(id);
    }

    public async Task<IEnumerable<OrganizerDto>> GetAllAsync()
    {
   var entities = await _organizerRepository.GetAllAsync();
     var dtos = _mapper.Map<IEnumerable<OrganizerDto>>(entities);
     return dtos;
  }

   public async Task<OrganizerDto> GetByIdAsync(Guid id)
  {
        var entity = await _organizerRepository.GetByIdAsync(id);
      if (entity == null)
        {
   return null;
        }
    var dto = _mapper.Map<OrganizerDto>(entity);
     return dto;
    }

    public async Task UpdateAsync(Guid id, OrganizerDto dto)
  {
       var existingEntity = await _organizerRepository.GetByIdAsync(id);
     if (existingEntity == null)
      {
     throw new KeyNotFoundException($"Organizer with id {id} not found.");
        }

      existingEntity.FullName = dto.FullName;
     existingEntity.Email = dto.Email;

  await _organizerRepository.UpdateAsync(id, existingEntity);
   }
}
