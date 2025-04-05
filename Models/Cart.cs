namespace EcommerceApp.Models
{
    public class Cart
    {
        public List<CartItem> CartItems { get; set; } = new List<CartItem>();

        public void AddCartItem(Product product)
        {
            CartItem cartItem = CartItems.FirstOrDefault(c => c.Product.ProductId == product.ProductId);
            if (cartItem == null)
            {
                CartItems.Add(new CartItem { Product = product, Quantity = 1 });
            } else
            {
                cartItem.Quantity += 1;
            }
        }

        public void RemoveCartItem(Product product) => CartItems.RemoveAll(c => c.Product.ProductId == product.ProductId);

        public decimal CalculateTotal() => CartItems.Sum(c => c.Product.Price * c.Quantity);
    }

    public class CartItem
    {
        public Product Product { get; set; }
        public int Quantity { get; set; }
    }
}
