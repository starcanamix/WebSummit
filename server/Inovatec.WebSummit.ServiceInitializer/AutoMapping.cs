using AutoMapper;
using Inovatec.WebSummit.Models.Entity;
using Inovatec.WebSummit.Models.ExternalSystems.Strapi;
using Inovatec.WebSummit.Models.ViewModels;

namespace Inovatec.WebSummit.ServiceInitializer
{
    public class AutoMapping : Profile
    {
        public AutoMapping()
        {
            CreateMap<User, UserViewModel>().ReverseMap();
            CreateMap<User, UserProfileModel>().ReverseMap();

            CreateMap<User, UserDto>()
                .ForMember(dest => dest.ProfilePicture, opt => opt.MapFrom(src =>
                    src.ProfilePictureNavigation != null ? src.ProfilePictureNavigation.ConvertToBase64() : null))
                .ForMember(dest => dest.CreatedOn, opt => opt.MapFrom(src => src.CreatedOn));

            CreateMap<Message, MessageDto>()
                .ForMember(dest => dest.Sender, opt => opt.MapFrom(src => src.Sender))
                .ReverseMap();

            CreateMap<ChatParticipant, ChatParticipantDto>().ReverseMap();

            CreateMap<Chat, ChatDto>()
                .ForMember(dest => dest.Users, opt => opt.MapFrom(src =>
                    src.ChatParticipants.Select(cp => cp.User)))
                .ForMember(dest => dest.Participants, opt => opt.MapFrom(src => src.ChatParticipants))
                .ForMember(dest => dest.LastMessage, opt => opt.MapFrom(src => src.LastMessage))
                .ReverseMap();

            CreateMap<AddNotificationDto, Notification>().ReverseMap();

            CreateMap<SaveLectureFeedbackRequest, LectureFeedbackDTO>()
                .ForMember(dest => dest.user_id, opt => opt.MapFrom(src => src.UserId))
                .ForMember(dest => dest.agenda, opt => opt.MapFrom(src => src.AgendaId));


            CreateMap<LectureFeedback, LectureFeedbackDTO>()
                .ForMember(dest => dest.agenda, opt => opt.MapFrom(src => src.Agenda.DocumentId));
        }
    }
}