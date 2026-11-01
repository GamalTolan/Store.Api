using Microsoft.AspNetCore.Identity;

namespace Store.Infrastructure.Identity;

public class ApplicationUser : IdentityUser<Guid>
{
    public ApplicationUser() => Id = Guid.NewGuid();
    public string? DisplayName { get; set; }

}
