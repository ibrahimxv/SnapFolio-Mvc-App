using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SnapFolio.Data;
using SnapFolio.ViewModels;

namespace SnapFolio.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _context;

    public HomeController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var model = new HomeViewModel
        {
            Profile = await _context.Profiles
                .AsNoTracking()
                .Include(x => x.SocialLinks)
                .FirstOrDefaultAsync(),

            Experiences = await _context.Experiences
                .AsNoTracking()
                .OrderByDescending(x => x.StartDate)
                .ToListAsync(),

            Educations = await _context.Educations
                .AsNoTracking()
                .OrderByDescending(x => x.StartDate)
                .ToListAsync(),

            Skills = await _context.Skills
                .AsNoTracking()
                .ToListAsync(),

            ProjectCategories = await _context.ProjectCategories
                .AsNoTracking()
                .ToListAsync(),

            Projects = await _context.Projects
                .AsNoTracking()
                .Include(x => x.ProjectCategory)
                .ToListAsync(),

            Services = await _context.Services
                .AsNoTracking()
                .ToListAsync(),

            Testimonials = await _context.Testimonials
                .AsNoTracking()
                .ToListAsync(),

            Counters = await _context.Counters
                .AsNoTracking()
                .ToListAsync()
        };

        return View(model);
    }
}