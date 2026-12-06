using AutoMapper;
using BoardGameHub.Core.Mapping;
using BoardGameHub.Data;
using BoardGameHub.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace BoardGameHub_Test
{
    public static class TestHelper
    {
        public const string OwnerId = "owner-user-id";
        public const string OtherUserId = "other-user-id";

        public static BoardGameHubDbContext CreateDbContext()
        {
            var options = new DbContextOptionsBuilder<BoardGameHubDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            var dbContext = new BoardGameHubDbContext(options);

            dbContext.Database.EnsureCreated();

            return dbContext;
        }

        public static IMapper CreateMapper()
        {
            var services = new ServiceCollection();

            services.AddLogging();
            services.AddAutoMapper(cfg => cfg.AddMaps(typeof(TournamentProfile).Assembly));

            return services
                .BuildServiceProvider()
                .GetRequiredService<IMapper>();
        }

        public static async Task<Shop> AddShopAsync(BoardGameHubDbContext dbContext, string? ownerId = OwnerId, bool approved = true, string? name = null)
        {
            var shop = new Shop
            {
                Name = name ?? "Test Shop " + Guid.NewGuid(),
                Description = "Test shop description",
                Owner = "Test Owner",
                OwnerId = ownerId,
                ApprovalStatus = approved
            };

            await dbContext.Shop.AddAsync(shop);
            await dbContext.SaveChangesAsync();

            return shop;
        }

        public static async Task<Game> AddGameAsync(BoardGameHubDbContext dbContext, int minParticipants = 2, int maxParticipants = 4, string? name = null)
        {
            var game = new Game
            {
                Name = name ?? "Test Game " + Guid.NewGuid(),
                MinParticipants = minParticipants,
                MaxParticipants = maxParticipants,
                Category = new Category
                {
                    Name = "Test Category " + Guid.NewGuid()
                }
            };

            await dbContext.Games.AddAsync(game);
            await dbContext.SaveChangesAsync();

            return game;
        }

        public static async Task<Tournament> AddTournamentAsync(
            BoardGameHubDbContext dbContext,
            Guid shopId,
            Guid gameId,
            int maxParticipants = 10,
            int currentParticipants = 0,
            bool status = true,
            DateTime? startDateAndTime = null,
            string title = "Test Tournament")
        {
            var tournament = new Tournament
            {
                Title = title,
                Description = "Test tournament description",
                StartDateAndTime = startDateAndTime ?? DateTime.Now.AddDays(7),
                MaxParticipants = maxParticipants,
                CurrentParticipants = currentParticipants,
                Status = status,
                ShopId = shopId,
                GameId = gameId
            };

            await dbContext.Tournament.AddAsync(tournament);
            await dbContext.SaveChangesAsync();

            return tournament;
        }

        public static async Task<TournamentRegistration> AddRegistrationAsync(BoardGameHubDbContext dbContext, Guid tournamentId, string userId)
        {
            var registration = new TournamentRegistration
            {
                TournamentId = tournamentId,
                UserId = userId,
                RegistrationDate = DateTime.Now
            };

            await dbContext.TournamentRegistration.AddAsync(registration);
            await dbContext.SaveChangesAsync();

            return registration;
        }
    }
}
