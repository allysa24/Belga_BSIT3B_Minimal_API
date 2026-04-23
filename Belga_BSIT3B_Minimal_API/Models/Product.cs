namespace Belga_BSIT3B_Minimal_API.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Price { get; set; }

        public int CategoryId { get; set; }
        public int SupplierId { get; set; }

        // make navigation OPTIONAL (important)
        public Category? Category { get; set; }
        public Supplier? Supplier { get; set; }
    }
}
