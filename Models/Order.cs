using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace EcommerceApp.Models
{
    public class Order
    {
        public int OrderId { get; set; }

        public string UserId { get; set; }
        public IdentityUser? User { get; set; }

        [DisplayFormat(DataFormatString = "{0:d}")]
        public DateTime OrderDate { get; set; }
        [DisplayFormat(DataFormatString = "{0:C}")]
        public decimal OrderTotal { get; set; }

        public ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
    }
}
