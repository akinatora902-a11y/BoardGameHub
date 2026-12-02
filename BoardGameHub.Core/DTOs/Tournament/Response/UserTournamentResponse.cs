namespace BoardGameHub.Core.DTOs.Tournament.Response
{
    public class UserTournamentResponse
    {
        public Guid TournamentId { get; set; }
        public string Title { get; set; } = null!;
        public DateTime StartDateAndTime { get; set; }
        public bool Status { get; set; }
        public DateTime RegistrationDate { get; set; }
        public Guid ShopId { get; set; }

    }
}
