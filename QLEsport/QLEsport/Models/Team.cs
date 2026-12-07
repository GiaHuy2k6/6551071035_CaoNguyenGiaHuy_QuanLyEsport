using System.ComponentModel.DataAnnotations;

namespace QLEsport.Models
{
    public class Team
    {
        [Key]
        public int TeamId { get; set; }

        [Required]
        [MaxLength(100)]
        public string TeamName { get; set; } = string.Empty;

        [MaxLength(20)]
        public string Tag { get; set; } = string.Empty;

        [MaxLength(50)]
        public string Region { get; set; } = string.Empty;

        [MaxLength(100)]
        public string Coach { get; set; } = string.Empty;

        public ICollection<Player> Players { get; set; } = new List<Player>();

        public override string ToString() =>
            string.IsNullOrWhiteSpace(Tag) ? TeamName : $"{TeamName} ({Tag})";
    }
}
