using Microsoft.EntityFrameworkCore;
using TeamProjectAPI.Models;

namespace TeamProjectAPI.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<TeamMember> TeamMembers => Set<TeamMember>();
        public DbSet<Hobby> Hobbies => Set<Hobby>();
        public DbSet<BreakfastFood> BreakfastFoods => Set<BreakfastFood>();
        public DbSet<FavoriteBook> FavoriteBooks => Set<FavoriteBook>();

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Seed TeamMembers
            modelBuilder.Entity<TeamMember>().HasData(
                new TeamMember { Id = 1, FullName = "Hunter McCurdy", Birthdate = new DateTime(2006, 6, 5), CollegeProgram = "Information Technology", YearInProgram = "Sophomore" },
                new TeamMember { Id = 2, FullName = "other teammate", Birthdate = new DateTime(1999, 8, 22), CollegeProgram = "Information Systems", YearInProgram = "Senior" },
                new TeamMember { Id = 3, FullName = "other teammate2", Birthdate = new DateTime(2001, 1, 10), CollegeProgram = "Software Engineering", YearInProgram = "Sophomore" }
            );

            // Seed Hobbies
            modelBuilder.Entity<Hobby>().HasData(
                new Hobby { Id = 1, Name = "Reading", Description = "Reading books and articles", Type = "Leisure", PopularityRank = 1, AverageHoursPerWeek = 7.5 },
                new Hobby { Id = 2, Name = "Running", Description = "Outdoor jogging and running", Type = "Fitness", PopularityRank = 2, AverageHoursPerWeek = 5 },
                new Hobby { Id = 3, Name = "Gaming", Description = "Playing video games", Type = "Entertainment", PopularityRank = 3, AverageHoursPerWeek = 10 }
            );

            // Seed BreakfastFoods
            modelBuilder.Entity<BreakfastFood>().HasData(
                new BreakfastFood { Id = 1, Name = "Pancakes", Calories = 350, IsVegetarian = true, CountryOfOrigin = "USA", Rating = 4.5f },
                new BreakfastFood { Id = 2, Name = "Bacon and Eggs", Calories = 500, IsVegetarian = false, CountryOfOrigin = "USA", Rating = 4.0f },
                new BreakfastFood { Id = 3, Name = "Croissant", Calories = 250, IsVegetarian = true, CountryOfOrigin = "France", Rating = 4.3f }
            );

            // Seed FavoriteBooks
            modelBuilder.Entity<FavoriteBook>().HasData(
                new FavoriteBook { Id = 1, Title = "The Great Gatsby", Author = "F. Scott Fitzgerald", Genre = "Classic", PublishedYear = 1925, Pages = 180 },
                new FavoriteBook { Id = 2, Title = "1984", Author = "George Orwell", Genre = "Dystopian", PublishedYear = 1949, Pages = 328 },
                new FavoriteBook { Id = 3, Title = "To Kill a Mockingbird", Author = "Harper Lee", Genre = "Classic", PublishedYear = 1960, Pages = 281 }
            );

            base.OnModelCreating(modelBuilder);
        }
    }
}