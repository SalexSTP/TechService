using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechService.Models
{
    public class RepairTask
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey(nameof(RepairOrder))]
        public int RepairOrderId { get; set; }
        public RepairOrder RepairOrder { get; set; }

        [Required]
        [MaxLength(100)]
        public string Description { get; set; }

        [Required]
        [Precision(10, 2)]
        public decimal Price { get; set; }
    }
}
