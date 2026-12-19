using Microsoft.AspNetCore.Identity;

namespace StayFlow.Infrastructure.Identity;

public sealed class StayFlowUser : IdentityUser<int>
{
    public string DisplayName { get; set; } = string.Empty;
}
