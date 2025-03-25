using Microsoft.AspNetCore.Identity;

namespace EcommerceApp.Models
{
    public class Order
    {
        public int OrderId { get; set; }

        public string UserId { get; set; }
        public IdentityUser? User { get; set; }

        public DateTime OrderDate { get; set; }
    }
}
