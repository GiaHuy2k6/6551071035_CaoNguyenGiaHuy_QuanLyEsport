using System.ComponentModel.DataAnnotations;

namespace QLEsport.Models
{
    public class Match
    {
        [Key]
        public int MatchId { get; set; }

        public int TeamAId { get; set; }
        public Team? TeamA { get; set; }

        public int TeamBId { get; set; }
        public Team? TeamB { get; set; }

        public DateTime MatchDate { get; set; } = DateTime.Now;

        [MaxLength(10)]
        public string Format { get; set; } = "BO3";

        public int ScoreA { get; set; }

        public int ScoreB { get; set; }

        [MaxLength(30)]
        public string Status { get; set; } = "Chưa đấu";
    }
}
