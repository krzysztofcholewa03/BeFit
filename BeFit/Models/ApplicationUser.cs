using Microsoft.AspNetCore.Identity;

namespace BeFit.Models
{
    // Nasz własny model użytkownika
    public class ApplicationUser : IdentityUser
    {
        // Na razie pusty – tu możesz później dodać np. Imię, Nazwisko itd.
        // public string FirstName { get; set; } = string.Empty;
    }
}
