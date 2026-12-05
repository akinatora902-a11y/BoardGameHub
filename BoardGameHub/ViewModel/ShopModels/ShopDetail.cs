using BoardGameHub.ViewModel.TournamentModels;

namespace BoardGameHub.ViewModel.ShopModels
{
    public class ShopDetail
    {
        public Guid Id { get; set; }
        public string? OwnerId { get; set; }
        public string Description { get; set; } = null!;
        public IEnumerable<TournamentIndex> Tournaments { get; set; }
            = new List<TournamentIndex>();
    }
}
