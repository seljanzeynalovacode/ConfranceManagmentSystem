using AutoMapper;
using ConfranceeMSApp.BLL.DTOs;
using ConfranceeMSApp.DAL.Entities;

namespace ConfranceeMSApp.BLL.Mapper;

public class CustomProfile : Profile
{
    public CustomProfile()
    {
        CreateMap<Person, PersonDto>().ReverseMap();
        CreateMap<Event, EventDto>().ReverseMap();
        CreateMap<Feedback, FeedbackDto>().ReverseMap();
        CreateMap<EventType, EventTypeDto>().ReverseMap();
        CreateMap<Invitation, InvitationDto>().ReverseMap();
        CreateMap<Organizer, OrganizerDto>().ReverseMap();
        CreateMap<Location, LocationDto>().ReverseMap();
        CreateMap<Notification, NotificationDto>().ReverseMap();
        CreateMap<Participation, ParticipationDto>().ReverseMap();


    }
}
