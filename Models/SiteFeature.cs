namespace EcomSaaS.Models
{
    public class SiteFeature
    {
        public int Id { get; set; }
        public string IconClass { get; set; }   // e.g. "icon-shipping"
        public string IconFsClass { get; set; } // e.g. "fs-22" (optional extra class)
        public string Title { get; set; }
        public string Description { get; set; }
        public int SortOrder { get; set; }
        public bool IsActive { get; set; } = true;
    }
}