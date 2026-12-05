using Microsoft.AspNetCore.Identity;

namespace LeaveFlow.Infrastructure.Identity;

// The sign-in account. It holds only login data. The role and leave data live in the Employee table.
public sealed class ApplicationUser : IdentityUser
{
    // True after an admin sets a temporary password, until the person chooses their own.
    public bool MustChangePassword { get; set; }
}
