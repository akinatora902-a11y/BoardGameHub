using AutoMapper;
using AutoMapper.QueryableExtensions;
using BoardGameHub.Core.Contracts;
using BoardGameHub.Core.DTOs.Shop.Response;
using BoardGameHub.Core.DTOs.Tournament.Request;
using BoardGameHub.Core.DTOs.Tournament.Response;
using BoardGameHub.Data;
using BoardGameHub.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace BoardGameHub.Core.Services
{
    public class TournamentServices(BoardGameHubDbContext dbContext, IMapper mapper) : ITournamentServices
    {
        public async Task<TournamentDetailsResponse?> DetailsAsync(Guid id, string userId)
        {
            if(id == Guid.Empty)
            {
                return null;
            }

            var tournament = await dbContext.Tournament
                .AsNoTracking()
                .Where(t => t.Id == id)
                .ProjectTo<TournamentDetailsResponse>(mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();

            if (tournament == null)
            {
                return null;
            }

            if (!string.IsNullOrWhiteSpace(userId))
            {
                tournament.IsUserRegistered = await dbContext.TournamentRegistration
                    .AnyAsync(r => r.TournamentId == id && r.UserId == userId);
            }

            return tournament;
        }

        public async Task<bool> LeaveTournamentAsync(Guid tournamentId, string userId)
        {
            if (string.IsNullOrWhiteSpace(userId) || tournamentId == Guid.Empty)
            {
                return false;
            }

            var result = await dbContext.TournamentRegistration
                .Where(r => tournamentId == r.TournamentId &&  userId == r.UserId)
                .FirstOrDefaultAsync();

            if (result == null) 
            {
                return false;
            }

            try
            {
                var tournament = await dbContext.Tournament.FindAsync(tournamentId);

                if (tournament != null && tournament.CurrentParticipants > 0)
                {
                    tournament.CurrentParticipants--;
                }

                dbContext.TournamentRegistration.Remove(result);
                await dbContext.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateException) 
            {
                return false;
            }
        }

        public async Task<TournamentRegistrationRequest> TournamentRegistration(string userId, Guid tournamentId)
        {
            if (userId == null || tournamentId == Guid.Empty)
            {
                throw new ArgumentNullException();
            }

            var tournament = await dbContext.Tournament
                .AsNoTracking()
                .Where(t => t.Id == tournamentId)
                .ProjectTo<FindTournamentRequest>(mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();
            if (tournament == null)
            {
                throw new ArgumentException("Tournament not found.");
            }

            if (!tournament.Status)
            {
                throw new ArgumentException("Registration for this tournament is closed.");
            }

            if (tournament.CurrentParticipants >= tournament.MaxParticipants)
            {
                throw new ArgumentException("Tournament is already full.");
            }
            if (tournament.StartDateAndTime <= DateTime.Now) 
            {
                throw new ArgumentException("This tournament has already started.");
            }

            bool isRegistraed = await dbContext.TournamentRegistration
                .AsNoTracking()
                .AnyAsync(u => u.UserId == userId && u.TournamentId == tournamentId);

            if (isRegistraed) 
            {
                throw new ArgumentException("You are already registered for this tournament.");
            }


            var request = new TournamentRegistrationRequest
            {
                UserId = userId,
                TournamentId = tournamentId,
                RegistrationDate = DateTime.Now,
            };

            try
            {
                var registration = mapper.Map<TournamentRegistration>(request);

                await dbContext.TournamentRegistration.AddAsync(registration);

                var tournamentEntity = await dbContext.Tournament.FindAsync(tournamentId);
                tournamentEntity!.CurrentParticipants++;

                await dbContext.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new ArgumentException("An error occurred while registering for the tournament.", ex);
            }

            return request;
        }

        public async Task<IEnumerable<TournamentIndexResponse>> TournamentsIndexAsync(Guid id)
        {
            if (id == Guid.Empty)
                throw new ArgumentNullException(nameof(id));

            var allTournament = await dbContext.Tournament
                .AsNoTracking()
                .Where(t => t.ShopId == id)
                .ProjectTo<TournamentIndexResponse>(mapper.ConfigurationProvider)
                .ToArrayAsync();

            return allTournament;
        }

        public async Task<IEnumerable<UserTournamentResponse>> UserTournamentAsync(string userId)
        {
            if (string.IsNullOrEmpty(userId))
            {
                throw new ArgumentNullException("User ID cannot be null or empty.");
            }

            var result = await dbContext.TournamentRegistration
                .AsNoTracking()
                .Where(u => u.UserId == userId)
                .OrderBy(r => r.Tournament.StartDateAndTime)
                .ProjectTo<UserTournamentResponse>(mapper.ConfigurationProvider)
                .ToArrayAsync();
            
            
            return result;
        }

        public async Task CreateTournamentAsync(CreateTournamentRequest request, string userId)
        {
            var shop = await dbContext.Shop
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == request.ShopId);

            if (shop == null)
            {
                throw new ArgumentException("Shop not found.");
            }

            if (shop.OwnerId != userId)
            {
                throw new ArgumentException("You do not own this shop.");
            }

            if (!shop.ApprovalStatus)
            {
                throw new ArgumentException("Shop not found.");
            }

            var game = await dbContext.Games
                .AsNoTracking()
                .FirstOrDefaultAsync(g => g.Id == request.GameId);

            if (game == null)
            {
                throw new ArgumentException("The selected game does not exist.");
            }

            if (request.StartDateAndTime <= DateTime.Now)
            {
                throw new ArgumentException("The tournament must start in the future.");
            }

            if (request.MaxParticipants < game.MinParticipants)
            {
                throw new ArgumentException($"This game needs at least {game.MinParticipants} players.");
            }

            var newTournament = mapper.Map<Tournament>(request);
            newTournament.CurrentParticipants = 0;
            newTournament.Status = true;

            await dbContext.Tournament.AddAsync(newTournament);
            await dbContext.SaveChangesAsync();
        }

        public async Task<CreateTournamentFormResponse> CreateTournamentFormAsync(Guid shopId, string userId)
        {
            var shop = await dbContext.Shop
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == shopId);

            if (shop == null)
            {
                throw new ArgumentException("Shop not found.");
            }

            if (shop.OwnerId != userId)
            {
                throw new ArgumentException("You do not own this shop.");
            }

            if (!shop.ApprovalStatus)
            {
                throw new ArgumentException("Shop not found.");
            }

            var games = await dbContext.Games
                .AsNoTracking()
                .OrderBy(g => g.Name)
                .Select(g => new GameOptionResponse
                {
                    Id = g.Id,
                    Name = g.Name + " (" + g.Category.Name + ")"
                })
                .ToListAsync();

            var result = new CreateTournamentFormResponse
            {
                ShopId = shop.Id,
                ShopName = shop.Name,
                Games = games
            };

            return result;
        }

        public async Task<Guid> DeleteTournamentAsync(Guid tournamentId, string userId)
        {
            if (tournamentId == Guid.Empty)
            {
                throw new KeyNotFoundException();
            }

            var tournament = await dbContext.Tournament
                .Include(t => t.Shop)
                .FirstOrDefaultAsync(t => t.Id == tournamentId);

            if (tournament == null)
            {
                throw new KeyNotFoundException();
            }

            if (tournament.Shop.OwnerId != userId)
            {
                throw new UnauthorizedAccessException();
            }

            var shopId = tournament.ShopId;

            var registrations = dbContext.TournamentRegistration
                .Where(r => r.TournamentId == tournamentId);

            dbContext.TournamentRegistration.RemoveRange(registrations);
            dbContext.Tournament.Remove(tournament);
            await dbContext.SaveChangesAsync();

            return shopId;
        }
    }
}
