using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SnapFolio.Application.DTOs;
using SnapFolio.Application.Interfaces;
using SnapFolio.ViewModels;

namespace SnapFolio.Controllers;

public class HomeController : Controller
{
    private readonly IHomeService _homeService;
    private readonly IContactService _contactService;

    public HomeController(IHomeService homeService, IContactService contactService)
    {
        _homeService = homeService;
        _contactService = contactService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var dto = await _homeService.GetHomeDataAsync(cancellationToken);
        return View(HomeViewModel.FromDto(dto));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Contact([Bind(Prefix = "ContactForm")] ContactFormViewModel contactForm, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            var dto = await _homeService.GetHomeDataAsync(cancellationToken);
            return View(nameof(Index), HomeViewModel.FromDto(dto, contactForm));
        }

        await _contactService.SendMessageAsync(
            new ContactMessageCreateDto(
                contactForm.Name,
                contactForm.Email,
                contactForm.Subject,
                contactForm.Message),
            cancellationToken);

        TempData["ContactSuccess"] = "Mesajınız uğurla göndərildi!";
        return RedirectToAction(nameof(Index), null, "contact");
    }

    [HttpGet]
    public async Task<IActionResult> ProjectDetails(Guid id, CancellationToken cancellationToken)
    {
        var project = await _homeService.GetProjectByIdAsync(id, cancellationToken);
        if (project is null)
        {
            return NotFound();
        }

        return View(project);
    }

    [HttpGet]
    public async Task<IActionResult> ServiceDetails(Guid id, CancellationToken cancellationToken)
    {
        var service = await _homeService.GetServiceByIdAsync(id, cancellationToken);
        if (service is null)
        {
            return NotFound();
        }

        return View(service);
    }

    [HttpGet]
    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}