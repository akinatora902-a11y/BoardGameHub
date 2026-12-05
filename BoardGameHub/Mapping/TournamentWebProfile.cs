using AutoMapper;
using BoardGameHub.Core.DTOs.Tournament.Request;
using BoardGameHub.Core.DTOs.Tournament.Response;
using BoardGameHub.ViewModel.TournamentModels;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BoardGameHub.Mapping
{
    public class TournamentWebProfile : Profile
    {
        public TournamentWebProfile() 
        {
            CreateMap<TournamentIndexResponse, TournamentIndex>();
            CreateMap<UserTournamentResponse, UserTournament>();
            CreateMap<TournamentDetailsResponse, TournamentDetails>();

            CreateMap<CreateTournament, CreateTournamentRequest>();
            CreateMap<GameOptionResponse, SelectListItem>()
                .ForMember(d => d.Text, o => o.MapFrom(s => s.Name))
                .ForMember(d => d.Value, o => o.MapFrom(s => s.Id.ToString()));
            CreateMap<CreateTournamentFormResponse, CreateTournament>();

        }
    }
}
