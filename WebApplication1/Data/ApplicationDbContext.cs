using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;

namespace WebApplication1.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options)
    {
        public DbSet<WebApplication1.Models.Jokes> Jokes { get; set; } = default!;
        public DbSet<WebApplication1.Models.Comment> Comments { get; set; } = default!;
        public DbSet<WebApplication1.Models.JokeVote> JokeVotes { get; set; } = default!;
    }
}
