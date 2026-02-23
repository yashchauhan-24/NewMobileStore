using System;
using System.ComponentModel.DataAnnotations;

namespace MobileStore.Models
{
    public class Review
    {
        public int Id { get; set; }

        [Required]
        [Range(1, 5)]
        public int Rating { get; set; }

        [StringLength(500)]
        public string Comment { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public string UserId { get; set; }
        public ApplicationUser User { get; set; }

        public int MobileId { get; set; }
        public Mobile Mobile { get; set; }
    }
}