namespace TeamProjectAPI.Models
{
    public class BreakfastFood
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Calories { get; set; }
        public bool IsVegetarian { get; set; }
        public string CountryOfOrigin { get; set; } = string.Empty;
        public float Rating { get; set; }
    }
}