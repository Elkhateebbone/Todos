using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using Todos.Models;

namespace Todos.Data
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {

      
            public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
            
            

        public DbSet<Todo> Todos { get; set; } = null;
        public DbSet<ApplicationUser> ApplicationUsers { get; set; } 

    }
}
