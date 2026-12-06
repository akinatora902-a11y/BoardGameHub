using AutoMapper;
using BoardGameHub.Common;
using BoardGameHub.Controllers;
using BoardGameHub.Core.Contracts;
using BoardGameHub.ViewModel.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BoardGameHub.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = RoleNames.Admin)]
    public class AdminController(IAdminServices adminServices, IMapper mapper) : BaseController
    {
        [HttpGet]
        public async Task<IActionResult> Index() 
        {
            var allShopsResponse = await adminServices.Index();
            var allShopsViewModel = mapper.Map<IEnumerable<AdminIndex>>(allShopsResponse);


            return View(allShopsViewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Approve(Guid id)
        {
            var approved = await adminServices.ApproveShopAsync(id);

            if (!approved)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
