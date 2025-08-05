namespace TeamProjectAPI.Models
{
    public class Hobby
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public int PopularityRank { get; set; }
        public double AverageHoursPerWeek { get; set; }
    }
}