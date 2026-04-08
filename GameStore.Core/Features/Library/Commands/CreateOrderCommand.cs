using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameStore.Core.Features.Library.Commands
{
    public class CreateOrderCommand
    {
        public Guid UserId { get; set; }
        public List<Guid> GameIds { get; set; }= new List<Guid>();
 
    }
}
