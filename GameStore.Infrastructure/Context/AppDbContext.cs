﻿﻿﻿﻿
using GameStore.Data.Entities;
﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿using Microsoft.EntityFrameworkCore;

namespace GameStore.Infrastructure.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<Game> Games => Set<Game>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Order> Orders => Set<Order>();
     
        public DbSet<OrderItem> OrderItems => Set<OrderItem>();
        public DbSet<LibraryItem> LibraryItems => Set<LibraryItem>();

        protected override void OnModelCreating(ModelBuilder mb)
        {
            mb.Entity<Game>().Property(g => g.Price).HasPrecision(18, 2);
            mb.Entity<OrderItem>().Property(o => o.Price).HasPrecision(18, 2);
            mb.Entity<Order>().Property(o => o.TotalPrice).HasPrecision(18, 2);

            mb.Entity<LibraryItem>()
                .HasIndex(li => new { li.UserId, li.GameId })
                .IsUnique();
        }
    }
}