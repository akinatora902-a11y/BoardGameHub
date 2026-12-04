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
            try
            {
                var userId = GetUserId();
                var result = await tournamentServices.TournamentRegistration(userId!, tournamentId);

                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                throw new ArgumentException("An error occurred while registering for the tournament.", ex);
            }
        }
    }
}
