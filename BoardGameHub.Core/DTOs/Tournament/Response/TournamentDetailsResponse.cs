using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BoardGameHub.Core.DTOs.Tournament.Response
{
    public class TournamentDetailsResponse
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public DateTime StartDateAndTime { get; set; }
        public int CurrentParticipants { get; set; }
        public int MaxParticipants { get; set; }
        public bool Status { get; set; }
        public Guid ShopId { get; set; }
        public string ShopName { get; set; } = null!;
        public Guid GameId { get; set; }
        public string GameName { get; set; } = null!;
        public bool IsUserRegistered { get; set; }
    }
}
