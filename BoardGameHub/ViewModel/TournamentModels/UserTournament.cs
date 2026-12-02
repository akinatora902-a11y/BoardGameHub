namespace BoardGameHub.ViewModel.TournamentModels
{
    public class UserTournament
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
