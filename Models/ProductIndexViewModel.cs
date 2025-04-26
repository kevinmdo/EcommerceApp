using Microsoft.AspNetCore.Mvc.Rendering;

namespace EcommerceApp.Models
{
    public class ProductIndexViewModel
    {
        public List<Product>? Products { get; set; }
        public SelectList? Categories { get; set; }
        public int? CategoryId { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public string? SearchString { get; set; }
    }
}
