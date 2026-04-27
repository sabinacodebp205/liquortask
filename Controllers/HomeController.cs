using Microsoft.AspNetCore.Mvc;
using LiquorShop.Models;
using LiquorShop.Models.ViewModels;

namespace LiquorShop.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            var products = new List<Productcs>
{
    new Productcs { Id = 1, Name = "Coca Cola", Price = 1.50m, ImageUrl = "/images/cocacola.jpg", Category = "Soft Drink", Seller = "Coca-Cola Company" },
    new Productcs { Id = 2, Name = "Pepsi", Price = 1.40m, ImageUrl = "/images/pepsi.jpg", Category = "Soft Drink", Seller = "PepsiCo" },
    new Productcs { Id = 3, Name = "Fanta Orange", Price = 1.30m, ImageUrl = "/images/fanta.jpg", Category = "Soft Drink", Seller = "Coca-Cola Company" },
    new Productcs { Id = 4, Name = "Sprite", Price = 1.30m, ImageUrl = "/images/sprite.jpg", Category = "Soft Drink", Seller = "Coca-Cola Company" },
    new Productcs { Id = 5, Name = "Red Bull", Price = 2.80m, ImageUrl = "/images/redbull.jpg", Category = "Energy Drink", Seller = "Red Bull GmbH" },
    new Productcs { Id = 6, Name = "Monster Energy", Price = 3.00m, ImageUrl = "/images/monster.jpg", Category = "Energy Drink", Seller = "Monster Beverage" },
    new Productcs { Id = 7, Name = "Ayran", Price = 1.00m, ImageUrl = "/images/ayran.jpg", Category = "Dairy Drink", Seller = "Local Brand" },
    new Productcs { Id = 8, Name = "Fresh Orange Juice", Price = 2.50m, ImageUrl = "/images/orangejuice.jpg", Category = "Juice", Seller = "Fresh Market" }
};
            var blogs = new List<Recentblog>
{
    new Recentblog
    {
        Id = 1,
        Title = "Our Signature Drinks Are Now Available",
        Description = "Discover our newly crafted signature drinks made with fresh ingredients and unique recipes that bring unforgettable taste to your table.",
        ImageUrl = "/images/blog1.jpg"
    },
    new Recentblog
    {
        Id = 2,
        Title = "Live Music Nights Every Friday",
        Description = "Join us every Friday for live music, great atmosphere, and special drink offers that make your night even more enjoyable.",
        ImageUrl = "/images/blog2.jpg"
    },
    new Recentblog
    {
        Id = 3,
        Title = "Fresh & Organic Ingredients",
        Description = "We use only fresh and organic ingredients in our drinks and meals to ensure quality, taste, and a healthy experience for our guests.",
        ImageUrl = "/images/blog3.jpg"
    },
    new Recentblog
    {
        Id = 4,
        Title = "New Summer Menu Launched",
        Description = "Our summer menu is finally here! Enjoy refreshing beverages and light meals perfect for hot days.",
        ImageUrl = "/images/blog4.jpg"
    },
    new Recentblog
    {
        Id = 5,
        Title = "Private Events & Reservations",
        Description = "Planning a special event? Book your private space with us and enjoy personalized service and exclusive menu options.",
        ImageUrl = "/images/blog5.jpg"
    },
    new Recentblog
    {
        Id = 6,
        Title = "Top Rated Customer Experience",
        Description = "Thanks to our amazing guests, we are proud to be one of the top-rated restaurants in the city with outstanding reviews.",
        ImageUrl = "/images/blog6.jpg"
    }
};

            HomeVM viewModel = new HomeVM
            {
                Productcs = products,
                Recentblogs = blogs
            };

            return View(viewModel);
        }  
    }
}
