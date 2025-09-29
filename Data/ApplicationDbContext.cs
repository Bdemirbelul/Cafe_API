using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VuePorjectApi.Models;

namespace VuePorjectApi.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUsers>
    {
        public ApplicationDbContext(DbContextOptions options)
            : base(options)
        {



        }

        public DbSet<MenuItem> MenuItems { get; set; }
        public DbSet<OrderHeader> OrderHeaders { get; set; }
        public DbSet<OrderDetails> OrderDetails { get; set; }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<MenuItem>().HasData(new MenuItem
            {
                Id = 9,
                Name = "Lotus Biscoff Cheesecake",
                Description = "Creamy cheesecake layered with caramel and topped with crunchy Biscoff crumble.",
                Image = "images/kafe1.jpg",
                Price = 5.99,
                Category = "Dessert",
                SpecialTag = "Best Seller"
            },
                new MenuItem
                {
                    Id = 10,
                    Name = "Galaxy Mousse Dome",
                    Description = "Shiny marble-glazed chocolate mousse dome with a cosmic look and rich taste.",
                    Image = "images/kahve2.jpg",
                    Price = 6.49,
                    Category = "Dessert",
                    SpecialTag = "New"
                },
                new MenuItem
                {
                    Id = 11,
                    Name = "Churro Bites",
                    Description = "Cinnamon-sugar coated churros served with warm chocolate and caramel dips.",
                    Image = "images/kahve3.jpg",
                    Price = 4.49,
                    Category = "Dessert",
                    SpecialTag = "Popular"
                },
                new MenuItem
                {
                    Id = 12,
                    Name = "Strawberry Shortcake Frappe",
                    Description = "A creamy strawberry shake blended with cake crumbs and topped with whipped cream.",
                    Image = "images/kahve4.jpg",
                    Price = 5.29,
                    Category = "Drink",
                    SpecialTag = "Seasonal"
                },
                new MenuItem
                {
                    Id = 13,
                    Name = "Nutella Lava Cookie",
                    Description = "Giant cookie with a gooey Nutella-filled center, served warm.",
                    Image = "images/kahve5.jpg",
                    Price = 3.99,
                    Category = "Dessert",
                    SpecialTag = "Hot"
                }
                );
           
        }
    }

}
