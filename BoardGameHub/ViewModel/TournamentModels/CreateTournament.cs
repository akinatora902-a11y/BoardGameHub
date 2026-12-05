using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;
using static BoardGameHub.Common.Application.Const.ApplicationConst;

namespace BoardGameHub.ViewModel.TournamentModels
{
    public class CreateTournament
    {
        [Required(ErrorMessage = "Title is required.")]
        [StringLength(TournamentTitleMaxLen, MinimumLength = 3, ErrorMessage = "Title must be between {2} and {1} characters.")]
        public string Title { get; set; } = null!;

        [Required(ErrorMessage = "Description is required.")]
        [StringLength(TournamentDescriptionMaxLen, MinimumLength = 10, ErrorMessage = "Description must be between {2} and {1} characters.")]
        public string Description { get; set; } = null!;

        [Display(Name = "Starts")]
        [Required(ErrorMessage = "Start date and time are required.")]
        public DateTime StartDateAndTime { get; set; }

        [Display(Name = "Max participants")]
        [Range(2, 500, ErrorMessage = "Max participants must be between {1} and {2}.")]
        public int MaxParticipants { get; set; }

        [Display(Name = "Shop")]
        [Required(ErrorMessage = "Please select a shop.")]
        public Guid? ShopId { get; set; }

        [Display(Name = "Game")]
        [Required(ErrorMessage = "Please select a game.")]
        public Guid? GameId { get; set; }
        public string ShopName { get; set; } = null!;
        public IEnumerable<SelectListItem> Games { get; set; } = new List<SelectListItem>();
    }
}
