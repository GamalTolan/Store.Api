using Microsoft.AspNetCore.Identity;

namespace Store.Infrastructure.Identity;

public class ApplicationRole : IdentityRole<Guid>
{
    public ApplicationRole() 
        => Id = Guid.NewGuid();
    public ApplicationRole(string name) : this()
        => Name = name;
    public string? Description { get; set; }


}
