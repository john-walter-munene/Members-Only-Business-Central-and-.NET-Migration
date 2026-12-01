namespace MembersOnly.Web.Services;

public interface IBusinessCentralClient
{
    // Create a Pending member in Business Central, and return its Member No.
    Task<string> RegisterMemberAsync(string identityUserId, string email, string firstName, string lastName);

    // Ask Business Central to activate a Pending member.
    Task ActivateMemberAsync(string identityUserId, string passcode);

    // Read the member's current status, or null if no member is linked to this Identity user.
    Task<string?> GetMembershipStatusAsync(string identityUserId);
    
}
