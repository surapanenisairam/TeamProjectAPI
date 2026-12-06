using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TeamProjectAPI.Migrations
{
    /// <inheritdoc />
    public partial class SeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "BreakfastFoods",
                columns: new[] { "Id", "Calories", "Cuisine", "Name", "Rating" },
                values: new object[,]
                {
                    { 1, 350, "American", "Pancakes", 5 },
                    { 2, 160, "Indian", "Idli", 4 },
                    { 3, 450, "Mexican", "Breakfast Burrito", 5 }
                });

            migrationBuilder.InsertData(
                table: "Hobbies",
                columns: new[] { "Id", "Category", "HoursPerWeek", "Name", "YearStarted" },
                values: new object[,]
                {
                    { 1, "Indoor", 8, "Gaming", 2012 },
                    { 2, "Indoor", 4, "Cooking", 2020 },
                    { 3, "Outdoor", 3, "Running", 2021 },
                    { 4, "Sport", 5, "Cricket", 2010 },
                    { 5, "Indoor", 2, "Reading", 2015 },
                    { 6, "Creative", 1, "Photography", 2022 }
                });

            migrationBuilder.InsertData(
                table: "Movies",
                columns: new[] { "Id", "Genre", "Rating", "ReleaseYear", "Title" },
                values: new object[,]
                {
                    { 1, "Sci-Fi", 9, 2010, "Inception" },
                    { 2, "Action", 9, 2008, "The Dark Knight" },
                    { 3, "Sci-Fi", 9, 2014, "Interstellar" }
                });

            migrationBuilder.InsertData(
                table: "TeamMembers",
                columns: new[] { "Id", "BirthDate", "CollegeProgram", "FullName", "YearInProgram" },
                values: new object[] { 1, new DateTime(2004, 12, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), "Information Technology", "Sai Ram Surapaneni", "Junior" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "BreakfastFoods",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "BreakfastFoods",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "BreakfastFoods",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Hobbies",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Hobbies",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Hobbies",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Hobbies",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Hobbies",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Hobbies",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Movies",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Movies",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Movies",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "TeamMembers",
                keyColumn: "Id",
                keyValue: 1);
        }
    }
}
