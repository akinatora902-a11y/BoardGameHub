namespace BoardGameHub.Core.DTOs.Game.Response
{
    public class GameIndexResponse
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public int MinParticipants { get; set; }
        public int MaxParticipants { get; set; }
        public string CategoryName { get; set; } = null!;
    }
}
