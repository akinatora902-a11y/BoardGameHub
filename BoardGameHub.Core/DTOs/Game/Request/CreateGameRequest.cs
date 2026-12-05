namespace BoardGameHub.Core.DTOs.Game.Request
{
    public class CreateGameRequest
    {
        public string Name { get; set; } = null!;
        public int MinParticipants { get; set; }
        public int MaxParticipants { get; set; }
        public Guid CategoryId { get; set; }
    }
}
