// Models/FooterLink.cs
using System.ComponentModel.DataAnnotations;

namespace EcomSaaS.Models
{
    public class FooterLink
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }

        [Required]
        public string Url { get; set; }

        [Required]
        public string Column { get; set; } // "Help" or "AboutUs"

        public int SortOrder { get; set; } = 0;

        public bool IsActive { get; set; } = true;

        public DateTime AddedDateTime { get; set; } = DateTime.Now;
    }
}