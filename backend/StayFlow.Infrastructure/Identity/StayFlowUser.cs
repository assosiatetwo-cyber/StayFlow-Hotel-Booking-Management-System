using Microsoft.AspNetCore.Identity;

namespace StayFlow.Infrastructure.Identity;

public sealed class StayFlowUser : IdentityUser<Guid>
{
    public string DisplayName { get; set; } = string.Empty;
}
