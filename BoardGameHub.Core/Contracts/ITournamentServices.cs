using BoardGameHub.Core.DTOs.Tournament.Request;
using BoardGameHub.Core.DTOs.Tournament.Response;

namespace BoardGameHub.Core.Contracts
{
    public interface ITournamentServices
    {
        Task<IEnumerable<TournamentIndexResponse>> TournamentsIndexAsync(Guid id);
        Task<TournamentRegistrationRequest> TournamentRegistration(string userId, Guid tournamentId);
        Task<IEnumerable<UserTournamentResponse>> UserTournamentAsync(string userId);
        Task<bool> LeaveTournamentAsync(Guid tournamentId, string userId);
        Task<TournamentDetailsResponse?> DetailsAsync(Guid id, string userId);
        Task<CreateTournamentFormResponse> CreateTournamentFormAsync(Guid shopId, string userId);
        Task CreateTournamentAsync(CreateTournamentRequest request, string userId);
        Task<Guid> DeleteTournamentAsync(Guid tournamentId, string userId);
    }
}
