namespace TeamProjectAPI.Models
{
    public class FavoriteBook
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public string Genre { get; set; } = string.Empty;
        public int PublishedYear { get; set; }
        public int Pages { get; set; }
    }
}