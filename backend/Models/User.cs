using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace FashionApp.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [EmailAddress]
        [MaxLength(255)]
        public string Email { get; set; } = string.Empty;
        [Required]
        public string PasswordHash { get; set; } = string.Empty;
        [MaxLength(50)]
        public string Role { get; set; } = "customer"; // admin, customer
        [MaxLength(100)]
        public string? FullName { get; set; }
        [MaxLength(20)]
        public string? Phone { get; set; }
        [MaxLength(500)]
        public string? Address { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}
