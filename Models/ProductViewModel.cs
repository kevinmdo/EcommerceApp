using System.ComponentModel.DataAnnotations;

namespace EcommerceApp.Models
{
    public class ProductViewModel
    {
        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        public string ProductName { get; set; }
        [DisplayFormat(DataFormatString = "{0:C}")]
        public decimal Price { get; set; }
        public string? Description { get; set; }
        public IFormFile? Image { get; set; }
    }
}
