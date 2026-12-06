using AutoMapper;
using Azure;
using Azure.Core;
using BoardGameHub.Controllers;
using BoardGameHub.Core.Contracts;
using BoardGameHub.Core.DTOs.Tournament.Request;
using BoardGameHub.ViewModel.TournamentModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BoardGameHub.Areas.Shop.Controllers
{
    public class ShopTournamentController(ITournamentServices shopTournamentServices, IGameServices gameServices, IMapper mapper) : BaseController
    {
        [HttpGet]
        public async Task<IActionResult> Create(Guid shopId)
        {
            try
            {
                var form = await shopTournamentServices.CreateTournamentFormAsync(shopId, GetUserId()!);
                var model = mapper.Map<CreateTournament>(form);
                model.StartDateAndTime = DateTime.Today.AddDays(7).AddHours(18);
                model.MaxParticipants = 16;

                return View(model);
            }
            catch (ArgumentException)
            {
                return BadRequest();
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateTournament model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var request = mapper.Map<CreateTournamentRequest>(model);
                    await shopTournamentServices.CreateTournamentAsync(request, GetUserId()!);

                    return RedirectToAction("Details", "Shop", new { id = model.ShopId });
                }
                catch (ArgumentException ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }
            else
            {
                return View(model);
            }

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                var shopId = await shopTournamentServices.DeleteTournamentAsync(id, GetUserId()!);

                TempData["Success"] = "Tournament deleted.";
                return RedirectToAction("Details", "Shop", new { id = shopId });
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
        }
    }
}
