using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace Ecommerce.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required]
        [StringLength(100)]
        public string FullName { get; set; } = null!;

        public DateTime DateRegistered { get; set; }
            = DateTime.UtcNow;

        // Orders placed by this customer
        public ICollection<Order> Orders { get; set; }
            = new List<Order>();

        public ICollection<Cart> Carts { get; set; }
    = new List<Cart>();
    }
}