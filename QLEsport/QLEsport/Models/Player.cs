using System.ComponentModel.DataAnnotations;

namespace QLEsport.Models
{
    public class Player
    {
        [Key]
        public int PlayerId { get; set; }

        [Required]
        [MaxLength(50)]
        public string IGN { get; set; } = string.Empty;

        [MaxLength(100)]
        public string FullName { get; set; } = string.Empty;

        [MaxLength(50)]
        public string Role { get; set; } = string.Empty;

        public int? Age { get; set; }

        public int? TeamId { get; set; }
        public Team? Team { get; set; }
    }
}
