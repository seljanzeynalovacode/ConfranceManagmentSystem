using AutoMapper;
using ConfranceeMSApp.BLL.DTOs;
using ConfranceeMSApp.BLL.Services.Interfaces;
using ConfranceeMSApp.DAL.Entities;
using ConfranceeMSApp.DAL.Repository;
using Microsoft.AspNetCore.Identity;

namespace ConfranceeMSApp.BLL.Services.Implementations;

public class PersonService : IPersonService
{
    private readonly IGenericRepository<Person> _personRepository;
    private readonly UserManager<IdentityUser> _userManager;
    private readonly IMapper _mapper;

    public PersonService(IGenericRepository<Person> personRepository, IMapper mapper, UserManager<IdentityUser> userManager)
    {
        _personRepository = personRepository;
        _mapper = mapper;
        _userManager = userManager;
    }

    public async Task AddAsync(PersonDto dto)
    {
        var entity = _mapper.Map<Person>(dto);
        string defaultPassword = "Salam123!";

        var user = new IdentityUser
        {
            UserName = dto.Email.Split("@")[0],
            Email = dto.Email
        };

        var response = await _userManager.CreateAsync(user, defaultPassword);

        if (!response.Succeeded)
        {
            var errors = string.Join("; ", response.Errors.Select(e => e.Description));
            throw new InvalidOperationException($"Failed to create user account: {errors}");
        }

        entity.UserId = user.Id; // FindByEmailAsync-ə ehtiyac yoxdur, user obyektinin özündə Id var artıq
        await _personRepository.AddAsync(entity);
    }

    public async Task DeleteAsync(Guid id)
    {
        var entity = await _personRepository.GetByIdAsync(id);
        if (entity != null)
        {
            await _personRepository.DeleteAsync(id);
            var user = await _userManager.FindByIdAsync(entity.UserId);
            if (user != null)
            {
                await _userManager.DeleteAsync(user);
            }
        }

    }

    public async Task<IEnumerable<PersonDto>> GetAllAsync()
    {
        var entities = await _personRepository.GetAllAsync();
        var dtos = _mapper.Map<IEnumerable<PersonDto>>(entities);
        return dtos;
    }

    public async Task<PersonDto> GetByIdAsync(Guid id)
    {
        var entity = await _personRepository.GetByIdAsync(id);
        if (entity == null)
        {
            return null;
        }
        var dto = _mapper.Map<PersonDto>(entity);
        return dto;
    }

    public async Task UpdateAsync(Guid id, PersonDto dto)
    {
        var existingEntity = await _personRepository.GetByIdAsync(id);
        if (existingEntity == null)
        {
            throw new KeyNotFoundException($"Person with id {id} not found.");
        }

        // Update basic properties
        existingEntity.FirstName = dto.FirstName;
        existingEntity.LastName = dto.LastName;
        existingEntity.DateOfBirth = dto.DateOfBirth;
        existingEntity.Phone = dto.Phone;
        existingEntity.Role = dto.Role;

        // Update email and username if changed
        if (!existingEntity.Email.Equals(dto.Email))
        {
            var user = await _userManager.FindByIdAsync(existingEntity.UserId);
            if (user != null)
            {
                user.Email = dto.Email;
                user.UserName = dto.Email.Split("@")[0];
                await _userManager.UpdateAsync(user);
            }
            existingEntity.Email = dto.Email;
        }

        await _personRepository.UpdateAsync(id, existingEntity);
    }
}
