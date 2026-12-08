using AutoMapper;
using BoardGameHub.Common;
using BoardGameHub.Controllers;
using BoardGameHub.Core.Contracts;
using BoardGameHub.Core.DTOs.Shop.Request;
using BoardGameHub.ViewModel.ShopModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static BoardGameHub.Common.Application.Const.ApplicationConst;

namespace BoardGameHub.Areas.Shop.Controllers
{
    [Area("Shop")]
    public class ShopController(IShopServices shopServices, IMapper mapper) : BaseController
    {

        [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Shop}, {RoleNames.User}")]
        public async Task<IActionResult> Index(int page = 1)
        {
            var paged = await shopServices.ShopIndexPagedAsync(page, ShopsPageSize);

            var model = new ShopIndexPage
            {
                Shops = mapper.Map<IEnumerable<ShopIndex>>(paged.Items),
                Page = paged.Page,
                TotalPages = paged.TotalPages
            };

            return View(model);
        }

        [HttpGet]
        [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Shop}")]
        public async Task<IActionResult> Create()
        {
            try
            {
                var shopFormRespons = await shopServices.CreateShopFormAsync(isAdmin, isShop);
                var shopForm = mapper.Map<CreateShop>(shopFormRespons);

                return View(shopForm);
            }
            catch (ArgumentException) 
            {
                return BadRequest();
            }
            
        }

        [HttpPost]
        [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Shop}")]
        public async Task<IActionResult> Create([FromForm] CreateShopRequest response)
        {

            if (ModelState.IsValid)
            {
                try
                {
                    var shopFormReques = await shopServices.CrateShopAsync(response, isAdmin, isShop, GetUserId());
                    var newShop = mapper.Map<CreateShop>(shopFormReques);

                    return RedirectToAction("Index", "Shop");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.InnerException?.Message ?? ex.Message);
                    return View(response);
                }
            }
            else
            {
                return View(response);
            }
        }

        [HttpPost]
        [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Shop}")]
        public async Task<IActionResult> Delete([FromRoute] Guid? id) 
        {
            var shopForDelete = await shopServices.DeleteShopFormAsync(id, GetUserId(), isAdmin);

            if (!shopForDelete) 
            {
                return NotFound();
            }

            return RedirectToAction("Index", "Shop");
        }

        [HttpGet]
        [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Shop}")]
        public async Task<IActionResult> Edit([FromRoute] Guid? id)
        {

            try
            {
                var shopFormReques = await shopServices.EditShopFormAsync(id, GetUserId(), isAdmin);
                var shopForEdit = mapper.Map<EditShop>(shopFormReques);

                return View(shopForEdit);
            }
            catch(ArgumentException)
            {
                return BadRequest();
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }

        }

        [HttpPost]
        [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Shop}")]
        public async Task<IActionResult> Edit(EditShop model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var request = mapper.Map<EditShopRequest>(model);
                    var result = await shopServices.EditShopRequestAsync(request, GetUserId(), isAdmin);

                    if (!result)
                    {
                        return NotFound();
                    }
                    return RedirectToAction(nameof(Index));
                }
                catch (ArgumentException ex) 
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                    return View(model);
                }
                catch (UnauthorizedAccessException)
                {
                    return Forbid();
                }
            }
            else
            {
                return View(model);
            }
        }

        [HttpGet]
        [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Shop}, {RoleNames.User}")]
        public async Task<IActionResult> Details(Guid? id)
        {
            var shopDetailResponse = await shopServices.DetailAsync(id);
            var shopDetail = mapper.Map<ShopDetail>(shopDetailResponse);

            if (shopDetailResponse == null)
            {
                return NotFound();
            }

            return View(shopDetail);
        }
    }
}
