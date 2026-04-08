using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameStore.Core.Features.Games.Commands
{
    public class DeleteGameCommand
    {
        public Guid Id { get; set; }
    }
}
