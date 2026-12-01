using System.ComponentModel.DataAnnotations;

namespace MembersOnly.Web.Models;

public class ActivateViewModel
{
    // The passcode the member types into the form.
    [Required(ErrorMessage = "Passcode is required.")]
    [DataType(DataType.Password)]
    public string Passcode { get; set; } = string.Empty;
}