using E_Commerce_Skincare_Beauty_Care.Data;
using E_Commerce_Skincare_Beauty_Care.Models;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

public class SiteInfoViewComponent : ViewComponent
{
    private readonly ApplicationDbContext _context;

    public SiteInfoViewComponent(ApplicationDbContext context)
    {
        _context = context;
    }

    public IViewComponentResult Invoke()
    {
        var settings = _context.SiteSettings.FirstOrDefault() ?? new SiteSettings();
        return View(settings);
    }
}