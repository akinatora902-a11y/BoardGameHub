using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BoardGameHub.Core.DTOs.Tournament.Response
{
    public class GameOptionResponse
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
    }
}
