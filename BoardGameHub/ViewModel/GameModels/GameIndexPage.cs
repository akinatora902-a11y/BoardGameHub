namespace BoardGameHub.ViewModel.GameModels
{
    public class GameIndexPage : PaginationViewModel
    {
        public IEnumerable<GameIndex> Games { get; set; } = new List<GameIndex>();
    }
}
