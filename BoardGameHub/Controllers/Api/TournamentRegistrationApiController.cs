using BoardGameHub.Core.Contracts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BoardGameHub.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class TournamentRegistrationApiController(ITournamentServices tournamentServices) : BaseController
    {
        [HttpPost("{tournamentId:guid}")]
        public async Task<IActionResult> Join([FromRoute] Guid tournamentId)
        {
            var userId = GetUserId();

            var result = await tournamentServices.TournamentRegistration(userId, tournamentId);
            
            return Ok(result);
        }
    }
}
