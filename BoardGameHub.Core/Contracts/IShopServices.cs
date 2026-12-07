using BoardGameHub.Core.DTOs;
using BoardGameHub.Core.DTOs.Shop.Request;
using BoardGameHub.Core.DTOs.Shop.Response;
using BoardGameHub.Core.Services;

namespace BoardGameHub.Core.Contracts
{
    public interface IShopServices
    {
        Task<IEnumerable<ShopIndexResponse>> ShopIndexAsync();
        Task<CreateShopResponse> CrateShopAsync(CreateShopRequest response, bool isAdmin, bool isShop, string userId);
        Task<CreateShopRequest> CreateShopFormAsync(bool isAdmin, bool isShop);
        Task <bool> DeleteShopFormAsync(Guid? Id, string userId, bool isAdmin);
        Task<EditShopResponse> EditShopFormAsync(Guid? id, string userId, bool isAdmin); 
        Task<bool> EditShopRequestAsync(EditShopRequest request, string userId, bool isAdmin);
        Task <ShopDetailResponse> DetailAsync(Guid? id);
        Task<IEnumerable<SearchRequest>> SearchAsync(SearchRequest request);
        Task<PagedResponse<ShopIndexResponse>> ShopIndexPagedAsync(int page, int pageSize);
    }
}
