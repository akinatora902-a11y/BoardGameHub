using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BoardGameHub.Core.DTOs.Tournament.Response
{
    public class CreateTournamentFormResponse
    {
        public Guid ShopId { get; set; }
        public string ShopName { get; set; } = null!;
        public IEnumerable<GameOptionResponse> Games { get; set; } = new List<GameOptionResponse>();
    }
}
