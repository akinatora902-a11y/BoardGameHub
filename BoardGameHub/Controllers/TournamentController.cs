using AutoMapper;
using BoardGameHub.Core.Contracts;
using BoardGameHub.ViewModel.TournamentModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BoardGameHub.Controllers
{
    public class TournamentController(ITournamentServices tournamentServices, IMapper mapper) : BaseController
    {
        [HttpGet]
        [Authorize(Roles = "Admin,User")]
        public async Task<IActionResult> UserTournaments() 
        {
            var userId = GetUserId();

            if (userId == null) 
            {
                return BadRequest();
            }

            var allUserTournametResponse = await tournamentServices.UserTournamentAsync(userId);
            var allUserTournametViewModel = mapper.Map<IEnumerable<UserTournament>>(allUserTournametResponse);

            return View(allUserTournametViewModel);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,User")]
        public async Task<IActionResult> Leave (Guid tournamentId)
        {
            var userId = GetUserId();

            var tournametForLeave = await tournamentServices.LeaveTournamentAsync(tournamentId, userId);

            if (!tournametForLeave)
            {
                return NotFound();
            }

            return RedirectToAction("UserTournaments", "Tournament");
        }

        [HttpGet]
        [Authorize(Roles = "Admin,User")]
        public async Task<IActionResult> Details(Guid id)
        {
            var userId = GetUserId();
            var response = await tournamentServices.DetailsAsync(id, userId);

            if (response == null)
            {
                return NotFound();
            }

            var model = mapper.Map<TournamentDetails>(response);
            return View(model);
        }
    }
}
