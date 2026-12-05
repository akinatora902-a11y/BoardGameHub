using AutoMapper;
using BoardGameHub.Core.DTOs.Game.Request;
using BoardGameHub.Core.DTOs.Game.Response;
using BoardGameHub.Data.Models;

namespace BoardGameHub.Core.Mapping
{
    public class GameProfile : Profile
    {
        public GameProfile()
        {
            CreateMap<Game, GameIndexResponse>();

            CreateMap<CreateGameRequest, Game>();

            CreateMap<Category, CategoryResponse>();
        }
    }
}
