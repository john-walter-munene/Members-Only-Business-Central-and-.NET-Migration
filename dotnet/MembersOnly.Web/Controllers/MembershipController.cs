using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MembersOnly.Web.Models;
using MembersOnly.Web.Services;

namespace MembersOnly.Web.Controllers;

// Only signed-in users can reach this controller.
[Authorize]
public class MembershipController : Controller
{
    private readonly UserManager<ApplicationUser> _users;
    private readonly IBusinessCentralClient _businessCentral;
    private readonly ILogger<MembershipController> _logger;

    public MembershipController(UserManager<ApplicationUser> users, IBusinessCentralClient businessCentral, ILogger<MembershipController> logger)
    {
        _users = users;
        _businessCentral = businessCentral;
        _logger = logger;
    }

    [HttpGet]
    public IActionResult Activate() => View(new ActivateViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Activate(ActivateViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        // Read the current user from the cookie, not from the form.
        var user = await _users.GetUserAsync(User);
        if (user is null) return Challenge();

        try
        {
            // Business Central checks the passcode and status, then activates the member.
            await _businessCentral.ActivateMemberAsync(user.Id, model.Passcode);
        }
        catch (Exception ex)
        {
            // Log the detail, but show the user a short message.
            _logger.LogWarning(ex, "Activation failed for {UserId}", user.Id);
            ModelState.AddModelError(string.Empty, "Activation failed. Check your passcode and try again.");
            return View(model);
        }

        return RedirectToAction("Index", "Home");
    }
}