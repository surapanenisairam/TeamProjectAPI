namespace TeamProjectApi.Models
{
    public class BreakfastFood
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Cuisine { get; set; } = string.Empty;
        public int Calories { get; set; }
        public int Rating { get; set; }
    }
}