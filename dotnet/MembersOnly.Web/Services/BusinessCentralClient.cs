
using System.Net.Http.Json;
using System.Text.Json;

namespace MembersOnly.Web.Services;

public class BusinessCentralClient : IBusinessCentralClient
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _configuration;

    public BusinessCentralClient(
        IHttpClientFactory httpClientFactory,
        IConfiguration configuration)
    {
        _httpClientFactory = httpClientFactory;
        _configuration = configuration;
    }

    public async Task<string> RegisterMemberAsync(
        string identityUserId,
        string email,
        string firstName,
        string lastName)
    {
        // Generate a Member No. for now.
        string memberNo = "M" +
            Guid.NewGuid().ToString("N")[..11].ToUpperInvariant();

        // AL sets membership status and registration dates.
        var payload = new
        {
            memberNo,
            identityUserId,
            firstName,
            lastName,
            email
        };

        var client = _httpClientFactory.CreateClient("BusinessCentral");

        var companyId = _configuration["BusinessCentral:CompanyId"];

        if (string.IsNullOrWhiteSpace(companyId))
        {
            throw new InvalidOperationException(
                "Business Central CompanyId is not configured.");
        }

        var url =
            $"{BaseApiUrl()}/companies({companyId})/clubMembers";

        using var response = await client.PostAsJsonAsync(url, payload);

        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync();

            throw new InvalidOperationException(
                $"Business Central rejected the member: {response.StatusCode} {body}");
        }

        return memberNo;
    }

    public async Task ActivateMemberAsync(
        string identityUserId,
        string passcode)
    {
        // Build the body with the same field names as the activation API.
        var payload = new
        {
            identityUserId,
            passcode
        };

        var client = _httpClientFactory.CreateClient("BusinessCentral");

        var companyId = _configuration["BusinessCentral:CompanyId"];

        if (string.IsNullOrWhiteSpace(companyId))
        {
            throw new InvalidOperationException(
                "Business Central CompanyId is not configured.");
        }

        var url =
            $"{BaseApiUrl()}/companies({companyId})/clubActivations";

        using var response = await client.PostAsJsonAsync(url, payload);

        // Business Central returns an error when an activation rule fails.
        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync();

            throw new InvalidOperationException(
                $"Business Central rejected activation: {response.StatusCode} {body}");
        }
    }

    public async Task<string?> GetMembershipStatusAsync(
        string identityUserId)
    {
        var client = _httpClientFactory.CreateClient("BusinessCentral");

        var companyId = _configuration["BusinessCentral:CompanyId"];

        if (string.IsNullOrWhiteSpace(companyId))
        {
            throw new InvalidOperationException(
                "Business Central CompanyId is not configured.");
        }

        // Filter by the Identity link, so the browser never chooses which member to read.
        var filter = $"identityUserId eq '{identityUserId}'";

        var url =
            $"{BaseApiUrl()}/companies({companyId})/clubMembers?$filter={Uri.EscapeDataString(filter)}&$select=membershipStatus";

        using var response = await client.GetAsync(url);

        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync();

            throw new InvalidOperationException(
                $"Business Central read failed: {response.StatusCode} {body}");
        }

        // Read the first matching member from the OData "value" array.
        using var stream = await response.Content.ReadAsStreamAsync();
        using var doc = await JsonDocument.ParseAsync(stream);

        var items = doc.RootElement.GetProperty("value");

        if (items.GetArrayLength() == 0)
        {
            return null;
        }

        return items[0].GetProperty("membershipStatus").GetString();
    }

    private string BaseApiUrl()
    {
        var baseUrl = _configuration["BusinessCentral:BaseUrl"]?.TrimEnd('/');
        var publisher = _configuration["BusinessCentral:Publisher"];
        var group = _configuration["BusinessCentral:Group"];
        var version = _configuration["BusinessCentral:ApiVersion"];

        if (string.IsNullOrWhiteSpace(baseUrl) ||
            string.IsNullOrWhiteSpace(publisher) ||
            string.IsNullOrWhiteSpace(group) ||
            string.IsNullOrWhiteSpace(version))
        {
            throw new InvalidOperationException(
                "Business Central API configuration is incomplete.");
        }

        return $"{baseUrl}/api/{publisher}/{group}/{version}";
    }
}