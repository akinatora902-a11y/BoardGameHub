using AutoMapper;
using BoardGameHub.Core.DTOs.Game.Request;
using BoardGameHub.Core.DTOs.Game.Response;
using BoardGameHub.ViewModel.GameModels;

namespace BoardGameHub.Mapping
{
    public class GameWebProfile : Profile
    {
        public GameWebProfile()
        {
            CreateMap<GameIndexResponse, GameIndex>();
            CreateMap<CreateGame, CreateGameRequest>();
        }
    }
}
