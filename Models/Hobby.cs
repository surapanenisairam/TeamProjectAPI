namespace TeamProjectApi.Models
{
    public class Hobby
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public int HoursPerWeek { get; set; }
        public int YearStarted { get; set; }
    }
}