using System.ComponentModel.DataAnnotations;

namespace TechService.Models
{
    public class Customer
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string FullName { get; set; }

        [Required]
        [MaxLength(20)]
        public string Phone { get; set; }

        [MaxLength(100)]
        public string? Email { get; set; } = null;

        public ICollection<Device> Devices = new List<Device>();
    }
}
