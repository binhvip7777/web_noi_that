namespace Sland.WinForms.Models
{
    public class ProductModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public decimal OldPrice { get; set; }
        public string ImageUrl { get; set; }
        public int CategoryId { get; set; }
        public string Material { get; set; }
        public string Dimensions { get; set; }
        public string Warranty { get; set; }
        public int Quantity { get; set; }
    }
}
