using AutoMapper;
using ConfranceeMSApp.BLL.DTOs;
using ConfranceeMSApp.BLL.Services.Interfaces;
using ConfranceeMSApp.DAL.Entities;
using ConfranceeMSApp.DAL.Repository;

namespace ConfranceeMSApp.BLL.Services.Implementations;

public class FeedbackService : IFeedbackService
{
    private readonly IGenericRepository<Feedback> _feedbackRepository;
    private readonly IMapper _mapper;

    public FeedbackService(IGenericRepository<Feedback> feedbackRepository, IMapper mapper)
  {
        _feedbackRepository = feedbackRepository;
        _mapper = mapper;
    }

    public async Task AddAsync(FeedbackDto dto)
  {
        var entity = _mapper.Map<Feedback>(dto);
     await _feedbackRepository.AddAsync(entity);
    }

    public async Task DeleteAsync(Guid id)
    {
        await _feedbackRepository.DeleteAsync(id);
    }

   public async Task<IEnumerable<FeedbackDto>> GetAllAsync()
    {
        var entities = await _feedbackRepository.GetAllAsync();
  var dtos = _mapper.Map<IEnumerable<FeedbackDto>>(entities);
        return dtos;
    }

   public async Task<FeedbackDto> GetByIdAsync(Guid id)
    {
        var entity = await _feedbackRepository.GetByIdAsync(id);
 if (entity == null)
  {
          return null;
   }
        var dto = _mapper.Map<FeedbackDto>(entity);
        return dto;
    }

    public async Task UpdateAsync(Guid id, FeedbackDto dto)
    {
        var entity = _mapper.Map<Feedback>(dto);
        await _feedbackRepository.UpdateAsync(id, entity);

    }
}
