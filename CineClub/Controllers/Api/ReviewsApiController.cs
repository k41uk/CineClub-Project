using CineClub.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace CineClub.Controllers.Api;

[ApiController]
[Route("api/reviews")]
public class ReviewsApiController : ControllerBase
{
    private readonly CineDbContext _context;
    private readonly UserManager<IdentityUser> _userManager;

    public ReviewsApiController(CineDbContext context, UserManager<IdentityUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    // GET: /api/reviews/{movieId}
    [HttpGet("{movieId}")]
    public async Task<IActionResult> GetReviewsByMovieId(int movieId)
    {
        var reviews = await _context.Reviews
            .Where(r => r.MovieId == movieId)
            .ToListAsync();

        var result = new List<object>();

        foreach (var review in reviews)
        {
            string? username = null;
            if (!string.IsNullOrEmpty(review.UserId))
            {
                var user = await _userManager.FindByIdAsync(review.UserId);
                username = user?.UserName;
            }

            result.Add(new
            {
                review = review.Content,
                reviewRate = review.Rating,
                reviewDate = review.CreatedAtUtc,
                username = username
            });
        }

        return Ok(result);
    }
}

