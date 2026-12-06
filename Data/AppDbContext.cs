using Microsoft.EntityFrameworkCore;
using TeamProjectApi.Models;

namespace TeamProjectApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<TeamMember> TeamMembers { get; set; }
        public DbSet<Hobby> Hobbies { get; set; }
        public DbSet<BreakfastFood> BreakfastFoods { get; set; }
        public DbSet<Movie> Movies { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<TeamMember>().HasData(
                new TeamMember { Id = 1, FullName = "Sai Ram Surapaneni", BirthDate = new DateTime(2004, 12, 31), CollegeProgram = "Information Technology", YearInProgram = "Junior" });

            modelBuilder.Entity<Hobby>().HasData(
                new Hobby { Id = 1, Name = "Gaming", Category = "Indoor", HoursPerWeek = 8, YearStarted = 2012 },
                new Hobby { Id = 2, Name = "Cooking", Category = "Indoor", HoursPerWeek = 4, YearStarted = 2020 },
                new Hobby { Id = 3, Name = "Running", Category = "Outdoor", HoursPerWeek = 3, YearStarted = 2021 },
                new Hobby { Id = 4, Name = "Cricket", Category = "Sport", HoursPerWeek = 5, YearStarted = 2010 },
                new Hobby { Id = 5, Name = "Reading", Category = "Indoor", HoursPerWeek = 2, YearStarted = 2015 },
                new Hobby { Id = 6, Name = "Photography", Category = "Creative", HoursPerWeek = 1, YearStarted = 2022 });

            modelBuilder.Entity<BreakfastFood>().HasData(
                new BreakfastFood { Id = 1, Name = "Pancakes", Cuisine = "American", Calories = 350, Rating = 5 },
                new BreakfastFood { Id = 2, Name = "Idli", Cuisine = "Indian", Calories = 160, Rating = 4 },
                new BreakfastFood { Id = 3, Name = "Breakfast Burrito", Cuisine = "Mexican", Calories = 450, Rating = 5 });

            modelBuilder.Entity<Movie>().HasData(
                new Movie { Id = 1, Title = "Inception", Genre = "Sci-Fi", ReleaseYear = 2010, Rating = 9 },
                new Movie { Id = 2, Title = "The Dark Knight", Genre = "Action", ReleaseYear = 2008, Rating = 9 },
                new Movie { Id = 3, Title = "Interstellar", Genre = "Sci-Fi", ReleaseYear = 2014, Rating = 9 });
        }
    }
}