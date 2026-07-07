using AutoMapper;
using ConfranceeMSApp.BLL.DTOs;
using ConfranceeMSApp.BLL.Services.Interfaces;
using ConfranceeMSApp.DAL.Entities;
using ConfranceeMSApp.DAL.Repository;

namespace ConfranceeMSApp.BLL.Services.Implementations;

public class ParticipationService : IParticipationService
{
private readonly IGenericRepository<Participation> _participationRepository;
   private readonly IMapper _mapper;

  public ParticipationService(IGenericRepository<Participation> participationRepository, IMapper mapper)
   {
    _participationRepository = participationRepository;
      _mapper = mapper;
   }

    public async Task AddAsync(ParticipationDto dto)
 {
     var entity = _mapper.Map<Participation>(dto);
   await _participationRepository.AddAsync(entity);
    }

    public async Task DeleteAsync(Guid id)
   {
      await _participationRepository.DeleteAsync(id);
  }

   public async Task<IEnumerable<ParticipationDto>> GetAllAsync()
{
      var entities = await _participationRepository.GetAllAsync();
      var dtos = _mapper.Map<IEnumerable<ParticipationDto>>(entities);
 return dtos;
    }

   public async Task<ParticipationDto> GetByIdAsync(Guid id)
 {
       var entity = await _participationRepository.GetByIdAsync(id);
    if (entity == null)
      {
    return null;
     }
      var dto = _mapper.Map<ParticipationDto>(entity);
   return dto;
    }

    public async Task UpdateAsync(Guid id, ParticipationDto dto)
    {
        var entity = _mapper.Map<Participation>(dto);
        await _participationRepository.UpdateAsync(id, entity);

    }
}
