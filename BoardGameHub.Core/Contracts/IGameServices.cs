using BoardGameHub.Core.DTOs.Game.Request;
using BoardGameHub.Core.DTOs.Game.Response;

namespace BoardGameHub.Core.Contracts
{
    public interface IGameServices
    {
        Task<IEnumerable<GameIndexResponse>> GameIndexAsync();
        Task<IEnumerable<CategoryResponse>> CategoryIndexAsync();
        Task CreateGameAsync(CreateGameRequest request);
    }
}
