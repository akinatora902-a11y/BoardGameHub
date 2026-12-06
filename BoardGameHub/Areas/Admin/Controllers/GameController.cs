using AutoMapper;
using BoardGameHub.Common;
using BoardGameHub.Controllers;
using BoardGameHub.Core.Contracts;
using BoardGameHub.Core.DTOs.Game.Request;
using BoardGameHub.ViewModel.GameModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BoardGameHub.Areas.Admin.Controllers
{
    [Authorize(Roles = RoleNames.Admin)]
    public class GameController(IGameServices gameServices, IMapper mapper) : BaseController
    {
        public async Task<IActionResult> Index()
        {
            var allGamesResponse = await gameServices.GameIndexAsync();
            var allGamesViewModel = mapper.Map<IEnumerable<GameIndex>>(allGamesResponse);

            return View(allGamesViewModel);
        }

        [HttpGet]
        [Authorize(Roles = RoleNames.Admin)]
        public async Task<IActionResult> Create()
        {
            var model = new CreateGame();
            await LoadCategoriesAsync(model);

            return View(model);
        }

        [HttpPost]
        [Authorize(Roles = RoleNames.Admin)]
        public async Task<IActionResult> Create(CreateGame model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var request = mapper.Map<CreateGameRequest>(model);
                    await gameServices.CreateGameAsync(request);

                    return RedirectToAction(nameof(Index));
                }
                catch (ArgumentException ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }

            await LoadCategoriesAsync(model);
            return View(model);
        }

        private async Task LoadCategoriesAsync(CreateGame model)
        {
            var categories = await gameServices.CategoryIndexAsync();

            model.Categories = categories
                .Select(c => new SelectListItem(c.Name, c.Id.ToString()))
                .ToList();
        }
    }
}
