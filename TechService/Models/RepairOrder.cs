using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TechService.Models.Enums;

namespace TechService.Models
{
    public class RepairOrder
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey(nameof(Device))]
        public int DeviceId;
        public Device Device { get; set; }

        [Required]
        [MaxLength(300)]
        public string ReportedProblem { get; set; }

        [Required]
        public DateTime CreatedOn { get; set; } = DateTime.Now;

        [Required]
        public Status Status { get; set; }

        public ICollection<RepairTask> RepairTasks = new List<RepairTask>();
    }
}
