using Microsoft.AspNetCore.Identity;

namespace Axiom.Infrastructure.Identity;

public class ApplicationUser: IdentityUser<Guid>
{
    public Guid? EmployeeId { get; set; }
}
