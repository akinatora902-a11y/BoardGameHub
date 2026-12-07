using BoardGameHub.Core.DTOs;
using BoardGameHub.Core.DTOs.Game.Request;
using BoardGameHub.Core.DTOs.Game.Response;
using BoardGameHub.Core.DTOs.Shop.Response;

namespace BoardGameHub.Core.Contracts
{
    public interface IGameServices
    {
        Task<IEnumerable<GameIndexResponse>> GameIndexAsync();
        Task<IEnumerable<CategoryResponse>> CategoryIndexAsync();
        Task CreateGameAsync(CreateGameRequest request);
        Task<PagedResponse<GameIndexResponse>> GameIndexPagedAsync(int page, int pageSize);
    }
}
