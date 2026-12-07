using AutoMapper;
using AutoMapper.QueryableExtensions;
using BoardGameHub.Core.Contracts;
using BoardGameHub.Core.DTOs;
using BoardGameHub.Core.DTOs.Game.Request;
using BoardGameHub.Core.DTOs.Game.Response;
using BoardGameHub.Core.Extensions;
using BoardGameHub.Data;
using BoardGameHub.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace BoardGameHub.Core.Services
{
    public class GameServices(BoardGameHubDbContext dbContext, IMapper mapper) : IGameServices
    {
        public async Task<IEnumerable<GameIndexResponse>> GameIndexAsync()
        {
            var allGame = await dbContext.Games
                .AsNoTracking()
                .OrderBy(g => g.Name)
                .ProjectTo<GameIndexResponse>(mapper.ConfigurationProvider)
                .ToListAsync();

            return allGame;
        }

        public async Task<IEnumerable<CategoryResponse>> CategoryIndexAsync()
        {
            var allCategory = await dbContext.Category
                .AsNoTracking()
                .OrderBy(c => c.Name)
                .ProjectTo<CategoryResponse>(mapper.ConfigurationProvider)
                .ToListAsync();

            return allCategory;
        }

        public async Task CreateGameAsync(CreateGameRequest request)
        {
            if (request == null)
            {
                throw new ArgumentException("The create game request cannot be null.");
            }

            request.Name = request.Name.Trim();

            if (request.MinParticipants > request.MaxParticipants)
            {
                throw new ArgumentException("Minimum players cannot exceed maximum players.");
            }

            bool gameExist = await dbContext.Games
                .AnyAsync(g => g.Name == request.Name);

            if (gameExist)
            {
                throw new ArgumentException("A game with this name already exists.");
            }

            bool categoryExist = await dbContext.Category
                .AnyAsync(c => c.Id == request.CategoryId);

            if (!categoryExist)
            {
                throw new ArgumentException("The selected category does not exist.");
            }

            var newGame = mapper.Map<Game>(request);

            await dbContext.Games.AddAsync(newGame);
            await dbContext.SaveChangesAsync();
        }

        public async Task<PagedResponse<GameIndexResponse>> GameIndexPagedAsync(int page, int pageSize)
        {
            var result = await dbContext.Games
                .AsNoTracking()
                .OrderBy(g => g.Name)
                .ProjectTo<GameIndexResponse>(mapper.ConfigurationProvider)
                .ToPagedAsync(page, pageSize);

            return result;
        }
    }
}
