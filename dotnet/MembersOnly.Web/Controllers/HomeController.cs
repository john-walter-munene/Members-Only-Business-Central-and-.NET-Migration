
using System.Diagnostics;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MembersOnly.Web.Models;
using MembersOnly.Web.Services;

namespace MembersOnly.Web.Controllers;

public class HomeController : Controller
{
    private readonly UserManager<ApplicationUser> _users;
    private readonly IBusinessCentralClient _businessCentral;
    private readonly ILogger<HomeController> _logger;

    public HomeController(
        UserManager<ApplicationUser> users,
        IBusinessCentralClient businessCentral,
        ILogger<HomeController> logger)
    {
        _users = users;
        _businessCentral = businessCentral;
        _logger = logger;
    }

    public async Task<IActionResult> Index()
    {
        // Default to null, which means guest or unknown status.
        string? status = null;

        if (User.Identity?.IsAuthenticated == true)
        {
            // Retrieve the authenticated ASP.NET Identity user.
            var user = await _users.GetUserAsync(User);

            if (user is not null)
            {
                try
                {
                    // Read membership status directly from Business Central.
                    status = await _businessCentral.GetMembershipStatusAsync(user.Id);
                }
                catch (Exception ex)
                {
                    // Keep the homepage working if Business Central is unavailable.
                    _logger.LogWarning(
                        ex,
                        "Could not read membership status for {UserId}",
                        user.Id);
                }
            }
        }

        ViewBag.MembershipStatus = status;

        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(
        Duration = 0,
        Location = ResponseCacheLocation.None,
        NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
        });
    }
}