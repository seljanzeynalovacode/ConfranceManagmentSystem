using AutoMapper;
using ConfranceeMSApp.BLL.DTOs;
using ConfranceeMSApp.BLL.Services.Interfaces;
using ConfranceeMSApp.DAL.Entities;
using ConfranceeMSApp.DAL.Repository;

namespace ConfranceeMSApp.BLL.Services.Implementations;

public class InvitationService : IInvitationService
{
    private readonly IGenericRepository<Invitation> _invitationRepository;
    private readonly IMapper _mapper;

    public InvitationService(IGenericRepository<Invitation> invitationRepository, IMapper mapper)
    {
        _invitationRepository = invitationRepository;
        _mapper = mapper;
    }

    public async Task AddAsync(InvitationDto dto)
    {
        var entity = _mapper.Map<Invitation>(dto);
        await _invitationRepository.AddAsync(entity);
    }

    public async Task DeleteAsync(Guid id)
    {
        await _invitationRepository.DeleteAsync(id);
    }

    public async Task<IEnumerable<InvitationDto>> GetAllAsync()
    {
        var entities = await _invitationRepository.GetAllAsync();
        var dtos = _mapper.Map<IEnumerable<InvitationDto>>(entities);
        return dtos;
    }

    public async Task<InvitationDto> GetByIdAsync(Guid id)
    {
        var entity = await _invitationRepository.GetByIdAsync(id);
        if (entity == null)
        {
            return null;
        }
        var dto = _mapper.Map<InvitationDto>(entity);
        return dto;
    }

    public async Task UpdateAsync(Guid id, InvitationDto dto)
    {
        var entity = _mapper.Map<Invitation>(dto);
        await _invitationRepository.UpdateAsync(id, entity);

    }
}
