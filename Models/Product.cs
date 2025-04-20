using System.ComponentModel.DataAnnotations;

namespace EcommerceApp.Models
{
    public class Product
    {
        public int ProductId { get; set; }

        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        public string ProductName { get; set; }
        public DateTime ProductDate { get; set; }
        [DisplayFormat(DataFormatString = "{0:C}")]
        public decimal Price { get; set; }
        public string? Description { get; set; }
        public string? ImageName { get; set; }

        public string ImagePath => "~/images/" + ImageName;
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
    }
}
