using Microsoft.AspNetCore.Identity;

namespace Auction.Domain.Entities.Auth;
public class AppUser : IdentityUser
{
    public string FullName { get; set; } = null!;


}
