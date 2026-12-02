namespace BoardGameHub.Core.DTOs.Tournament.Response
{
    public class UserTournamentResponse
    {
        public Guid TournamentId { get; set; }
        public string TournamentTitle { get; set; } = null!;
        public DateTime TournamentStartDateAndTime { get; set; }
        public bool Status { get; set; }
        public DateTime RegistrationDate { get; set; }
        public Guid TournamentShopId { get; set; }
        public bool TournamentStatus { get; set; }
    }

}

