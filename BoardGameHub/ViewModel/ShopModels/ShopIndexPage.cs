namespace BoardGameHub.ViewModel.ShopModels
{
    public class ShopIndexPage : PaginationViewModel
    {
        public IEnumerable<ShopIndex> Shops { get; set; } = new List<ShopIndex>();
    }
}
