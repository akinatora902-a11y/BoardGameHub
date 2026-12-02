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
                .Where(t => t.Id == tournamentId)
                .ProjectTo<FindTournament>(mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();

            if (tournament.CurrentParticipants >= tournament.MaxParticipants)
            {
                throw new ArgumentException("Tournament is already full.");
            }
            if (tournament.StartDateAndTime <= DateTime.Now) 
            {
                throw new ArgumentException("This tournament has already started.");
            }

            bool isRegistraed = await dbContext.TournamentRegistration
                .AnyAsync(u => userId == u.UserId);

            if (isRegistraed) 
            {
                throw new ArgumentException("This user has already started.");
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
                .Where(u => u.UserId == userId)
                .OrderBy(r => r.Tournament.StartDateAndTime)
                .ProjectTo<UserTournamentResponse>(mapper.ConfigurationProvider)
                .ToArrayAsync();
            
            
            return result;
        }
    }
}
