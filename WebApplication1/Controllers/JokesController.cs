using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;
using Microsoft.AspNetCore.Authorization;

namespace WebApplication1.Controllers
{
    [Microsoft.AspNetCore.Authorization.Authorize]
    public class JokesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public JokesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Jokes
        public async Task<IActionResult> Index()
        {
            var jokes = await _context.Jokes.ToListAsync();

            var votes = await _context.JokeVotes.ToListAsync();
            var likes = new Dictionary<int, int>();
            var dislikes = new Dictionary<int, int>();

            foreach (var v in votes)
            {
                if (v.IsLike)
                {
                    likes[v.JokeId] = likes.GetValueOrDefault(v.JokeId) + 1;
                }
                else
                {
                    dislikes[v.JokeId] = dislikes.GetValueOrDefault(v.JokeId) + 1;
                }
            }

            ViewBag.Likes = likes;
            ViewBag.Dislikes = dislikes;

            return View(jokes);
        }
        public async Task<IActionResult> ShowSearchForm()
        {
            return View();
        }
        public async Task<IActionResult> ShowSearchResult(string SearchPhrase)
        {
            return View("Index", await _context.Jokes.Where(j => j.JokeQuestion.Contains(SearchPhrase)).ToListAsync());
        }

        [Authorize]
        public IActionResult Profile()
        {
            var email = User?.Identity?.Name ?? string.Empty;
            var userId = User?.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

            ViewBag.Email = email;
            ViewBag.UserId = userId;

            return View();
        }
        
        
        // GET: Jokes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var jokes = await _context.Jokes
                .FirstOrDefaultAsync(m => m.id == id);
            if (jokes == null)
            {
                return NotFound();
            }

            var comments = await _context.Comments.Where(c => c.JokeId == id).OrderByDescending(c => c.Created).ToListAsync();
            var likesCount = await _context.JokeVotes.CountAsync(v => v.JokeId == id && v.IsLike);
            var dislikesCount = await _context.JokeVotes.CountAsync(v => v.JokeId == id && !v.IsLike);

            ViewBag.Comments = comments;
            ViewBag.LikesCount = likesCount;
            ViewBag.DislikesCount = dislikesCount;

            return View(jokes);
        }

        // GET: Jokes/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Jokes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("id,JokeQuestion,JokeAnswer,Profile,Likes")] Jokes jokes)
        {
            if (ModelState.IsValid)
            {
                _context.Add(jokes);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(jokes);
        }

        // GET: Jokes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var jokes = await _context.Jokes.FindAsync(id);
            if (jokes == null)
            {
                return NotFound();
            }
            return View(jokes);
        }

        // POST: Jokes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("id,JokeQuestion,JokeAnswer,Profile,Likes")] Jokes jokes)
        {
            if (id != jokes.id)
            {
                return NotFound();
            }
             
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(jokes);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!JokesExists(jokes.id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(jokes);
        }

        // GET: Jokes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var jokes = await _context.Jokes
                .FirstOrDefaultAsync(m => m.id == id);
            if (jokes == null)
            {
                return NotFound();
            }

            return View(jokes);
        }

        // POST: Jokes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var jokes = await _context.Jokes.FindAsync(id);
            if (jokes != null)
            {
                _context.Jokes.Remove(jokes);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool JokesExists(int id)
        {
            return _context.Jokes.Any(e => e.id == id);
        }
    }
}
