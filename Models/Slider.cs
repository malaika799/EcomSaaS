namespace EcomSaaS.Models
{
    public class Slider
    {
        public int Id { get; set; }
        public string ImageUrl { get; set; }
        public string Heading { get; set; }
        public string Subtitle { get; set; }
        public string ButtonText { get; set; }
        public string ButtonLink { get; set; }
        public int SortOrder { get; set; }
        public bool IsActive { get; set; } = true;
    }
}