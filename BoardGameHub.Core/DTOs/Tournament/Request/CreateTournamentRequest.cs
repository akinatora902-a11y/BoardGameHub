using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BoardGameHub.Core.DTOs.Tournament.Request
{
    public class CreateTournamentRequest
    {
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public DateTime StartDateAndTime { get; set; }
        public int MaxParticipants { get; set; }
        public Guid ShopId { get; set; }
        public Guid GameId { get; set; }
    }
}
