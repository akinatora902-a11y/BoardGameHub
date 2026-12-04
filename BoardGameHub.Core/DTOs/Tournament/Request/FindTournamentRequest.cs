using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BoardGameHub.Core.DTOs.Tournament.Request
{
    public class FindTournamentRequest
    {
        public Guid Id { get; set; }
        public DateTime StartDateAndTime { get; set; }
        public int MaxParticipants { get; set; }
        public int CurrentParticipants { get; set; }
        public bool Status { get; set; }
    }
}
