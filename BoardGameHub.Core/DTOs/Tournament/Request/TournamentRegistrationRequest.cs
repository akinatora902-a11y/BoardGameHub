namespace BoardGameHub.Core.DTOs.Tournament.Request
{
    public class TournamentRegistrationRequest
    {
        public string UserId {  get; set; } = null!;
        public Guid TournamentId { get; set; }
        public DateTime RegistrationDate { get; set; }
    }
}
