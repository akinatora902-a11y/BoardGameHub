using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;
using static BoardGameHub.Common.Entity.Const.Game;

namespace BoardGameHub.ViewModel.GameModels
{
    public class CreateGame
    {
        [Required(ErrorMessage = "Name is required.")]
        [StringLength(GameNameMaxLen, MinimumLength = GameNameMinLen, ErrorMessage = "Name must be between {2} and {1} characters.")]
        public string Name { get; set; } = null!;

        [Display(Name = "Minimum players")]
        [Range(GameMinPlayers, GameMaxPlayers, ErrorMessage = "Minimum players must be between {1} and {2}.")]
        public int MinParticipants { get; set; }

        [Display(Name = "Maximum players")]
        [Range(GameMinPlayers, GameMaxPlayers, ErrorMessage = "Maximum players must be between {1} and {2}.")]
        public int MaxParticipants { get; set; }

        [Display(Name = "Category")]
        [Required(ErrorMessage = "Please select a category.")]
        public Guid? CategoryId { get; set; }

        [ValidateNever]
        public IEnumerable<SelectListItem> Categories { get; set; } = new List<SelectListItem>();
    }
}
