using Microsoft.AspNetCore.Identity;

namespace EcommerceApp.Models
{
    public class Review
    {
        public int ReviewId { get; set; }

        public int ProductId { get; set; }
        public Product? Product { get; set; }

        public string UserId { get; set; }
        public IdentityUser? User { get; set; }

        public string Title { get; set; }
        public string Description { get; set; }
        public int Rating { get; set; }
        public DateTime ReviewDate { get; set; }
    }
}
