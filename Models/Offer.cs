using System;
using System.ComponentModel.DataAnnotations;

namespace EcomSaaS.Models
{
    public class Offer
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; }  // e.g. "Spring Clearance Event: Save Up to 70%"

        [MaxLength(500)]
        public string Description { get; set; }  // optional detailed text

        public DateTime StartDate { get; set; } = DateTime.Now;
        public DateTime? EndDate { get; set; }

        public bool IsActive { get; set; } = true;
    }
}

