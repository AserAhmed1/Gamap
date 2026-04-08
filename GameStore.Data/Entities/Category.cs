using GameStore.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameStore.Data.Entities
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;//  Games like Action, Adventure, RPG, etc.


        public ICollection<Game> Games { get; set; } = [];
    }
}
