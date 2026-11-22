using APIFirstTask.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
namespace APIFirstTask.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Publisher> Publishers { get; set; }
        public DbSet<Author> Authors { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<BookSubImage> BookSubImages { get; set; }
        public DbSet<ApplicationUserOtp> ApplicationUserOtps { get; set; }
        public DbSet<Cart> Carts { get; set; }


        /// we done dependency injection
        /// through "AppSettings.Json" and "Program.cs"


        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    base.OnConfiguring(optionsBuilder);

        //    optionsBuilder.UseSqlServer("Data Source=DESKTOP-8FGDB4A;initial catalog=PublisherManagmentSystem;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;");
        //}


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Category>().HasData(

                new Category { Id = 1, Name = "Electronics", Description = "All electronic devices", Status = true },
                new Category { Id = 2, Name = "Clothes", Description = "Fashion and apparel", Status = false },
                new Category { Id = 3, Name = "Books", Description = "Educational and fiction books", Status = true },
                new Category { Id = 4, Name = "Laptops", Description = "Gaming and work laptops", Status = true }

                );

            modelBuilder.Entity<Author>().HasData(
            new Author { Id = 1, Name = "al deep", Description = "Famous American Author known for Titanic and Inception", Logo = "Author1.jpg" },
            new Author { Id = 2, Name = "med7t", Description = "American Author famous for Mission Impossible series", Logo = "Author2.jpg" },
            new Author { Id = 3, Name = "Rania", Description = "Known for playing Iron Man in Marvel Publishertic Universe", Logo = "Author3.jpg" },
            new Author { Id = 4, Name = "Raneem", Description = "Famous actress known for Black Widow", Logo = "Author4.jpg" },
            new Author { Id = 5, Name = "Nancy", Description = "Irish Author known for Oppenheimer and Peaky Blinders", Logo = "Author5.jpg" },
            new Author { Id = 6, Name = "hadeer", Description = "Famous Author known for Fight Club and Se7en", Logo = "Author6.jpg" },
            new Author { Id = 7, Name = "Mena", Description = "American Author known for Men in Black and Pursuit of Happyness", Logo = "Author7.jpg" }
        );

            modelBuilder.Entity<Publisher>().HasData(
            new Publisher { Id = 1, Name = "ahmed", Description = "Premium Publisher experience with large screens and comfortable seating", Status = true, Logo = "cenima1.jpg" },
            new Publisher { Id = 2, Name = "3bdo", Description = "Immersive Publishertic experience with crystal clear sound and giant screens", Status = true, Logo = "cenima2.jpg" },
            new Publisher { Id = 3, Name = "m7mad Publisher", Description = "Modern Publisher halls featuring the latest blockbusters", Status = true, Logo = "cenima3.jpg" },
            new Publisher { Id = 4, Name = "yasser", Description = "Luxury Publisher with reclining seats and in-seat dining service", Status = true, Logo = "cenima4.jpg" },
            new Publisher { Id = 5, Name = "tarek", Description = "One of the largest Publisher complexes with multiple screens", Status = true, Logo = "cenima5.jpg" },
            new Publisher { Id = 6, Name = "zyad", Description = "State-of-the-art facility for ultimate Book entertainment", Status = false, Logo = "cenima6.jpg" }
            
            );


            // Seed Books Data
            modelBuilder.Entity<Book>().HasData(
                new Book
                {
                    Id = 1,
                    Name = "Inception",
                    Description = "A thief who steals corporate secrets through the use of dream-sharing technology.",
                    Status = true,
                    Price = 150.00m,
                    DateTime = new DateTime(2026, 11, 1, 20, 0, 0),
                    MainImg = "Book1.jpg",
                    CategoryId = 1,
                    PublisherId = 1
                },
                new Book
                {
                    Id = 2,
                    Name = "Interstellar",
                    Description = "A team of explorers travel through a wormhole in space in an attempt to ensure humanity's survival.",
                    Status = true,
                    Price = 180.00m,
                    DateTime = new DateTime(2026, 11, 5, 21, 30, 0),
                    MainImg = "Book2.jpg",
                    CategoryId = 1,
                    PublisherId = 2
                },
                new Book
                {
                    Id = 3,
                    Name = "The Dark Knight",
                    Description = "When the menace known as the Joker wreaks havoc and chaos on the people of Gotham.",
                    Status = true,
                    Price = 160.00m,
                    DateTime = new DateTime(2026, 11, 10, 19, 0, 0),
                    MainImg = "Book3.jpg",
                    CategoryId = 2,
                    PublisherId = 3
                }
            );

        }
    }
}
