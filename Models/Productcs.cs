namespace LiquorShop.Models
{
    public class Productcs
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string ImageUrl { get; set; }

        public string Category { get; set; }  
        public string Seller { get; set; }    
    }
}
