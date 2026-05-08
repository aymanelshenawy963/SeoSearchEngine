using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SeoSearchEngine.API.Data;

namespace SeoSearchEngine.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SearchController : ControllerBase
{
    private readonly AppDbContext _context;

    public SearchController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Search(string query)
    {
        var results = await _context.Websites
            .Where(w =>
                w.Title.Contains(query) ||
                w.Keywords.Contains(query) ||
                w.Description.Contains(query))
            .ToListAsync();

        return Ok(results);
    }

    [HttpPut("visit/{id}")]
    public async Task<IActionResult> UpdateVisit(int id)
    {
        var website = await _context.Websites.FindAsync(id);

        if (website == null)
            return NotFound();

        website.VisitCount++;

        await _context.SaveChangesAsync();

        return Ok(website);
    }
}