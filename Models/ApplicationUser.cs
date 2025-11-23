using Microsoft.AspNetCore.Identity;
using TequilasRestaurent.Models;

namespace TequilasRestaurant.Models
{
    public class ApplicationUser : IdentityUser
    {
        public ICollection<Order>? Orders { get; set; }
    }
}
