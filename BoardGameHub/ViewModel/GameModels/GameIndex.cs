namespace BoardGameHub.ViewModel.GameModels
{
    public class GameIndex
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public int MinParticipants { get; set; }
        public int MaxParticipants { get; set; }
        public string CategoryName { get; set; } = null!;
    }
}
