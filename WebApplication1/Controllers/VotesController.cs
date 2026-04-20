using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Data;
using WebApplication1.Models;
using System.Threading.Tasks;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;

namespace WebApplication1.Controllers
{
    [Authorize]
    public class VotesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public VotesController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Vote(int jokeId, bool isLike)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var existing = await _context.JokeVotes.FirstOrDefaultAsync(v => v.JokeId == jokeId && v.UserId == userId);
            if (existing != null)
            {
                if (existing.IsLike == isLike)
                {
                    // toggle off
                    _context.JokeVotes.Remove(existing);
                }
                else
                {
                    existing.IsLike = isLike;
                    _context.JokeVotes.Update(existing);
                }
            }
            else
            {
                _context.JokeVotes.Add(new JokeVote { JokeId = jokeId, UserId = userId, IsLike = isLike });
            }

            await _context.SaveChangesAsync();

            return RedirectToAction("Details", "Jokes", new { id = jokeId });
        }
    }
}
