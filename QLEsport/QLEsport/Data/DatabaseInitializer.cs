using QLEsport.Models;

namespace QLEsport.Data
{
    public static class DatabaseInitializer
    {
        public static void Initialize()
        {
            using var context = new AppDbContext();
            context.Database.EnsureCreated();

            if (context.Teams.Any())
                return;

            var gam = new Team { TeamName = "GAM Esports", Tag = "GAM", Region = "VCS", Coach = "Archie" };
            var t1 = new Team { TeamName = "T1", Tag = "T1", Region = "LCK", Coach = "kkOma" };
            var geng = new Team { TeamName = "Gen.G", Tag = "GEN", Region = "LCK", Coach = "KIM" };
            var ts = new Team { TeamName = "Team Secret", Tag = "TS", Region = "VCS", Coach = "Naul" };

            context.Teams.AddRange(gam, t1, geng, ts);
            context.SaveChanges();

            context.Players.AddRange(
                new Player { IGN = "Levi", FullName = "Đỗ Duy Khánh", Role = "Jungle", Age = 27, TeamId = gam.TeamId },
                new Player { IGN = "Kiaya", FullName = "Trần Duy Sang", Role = "Top", Age = 24, TeamId = gam.TeamId },
                new Player { IGN = "Faker", FullName = "Lee Sang-hyeok", Role = "Mid", Age = 29, TeamId = t1.TeamId },
                new Player { IGN = "Keria", FullName = "Ryu Min-seok", Role = "Support", Age = 23, TeamId = t1.TeamId },
                new Player { IGN = "Chovy", FullName = "Jeong Ji-hoon", Role = "Mid", Age = 24, TeamId = geng.TeamId },
                new Player { IGN = "Eddie", FullName = "Hoàng Công Nghĩa", Role = "ADC", Age = 22, TeamId = ts.TeamId }
            );

            context.Matches.AddRange(
                new Match
                {
                    TeamAId = gam.TeamId,
                    TeamBId = ts.TeamId,
                    MatchDate = DateTime.Today.AddDays(-1).AddHours(17),
                    Format = "BO3",
                    ScoreA = 2,
                    ScoreB = 1,
                    Status = "Đã kết thúc"
                },
                new Match
                {
                    TeamAId = t1.TeamId,
                    TeamBId = geng.TeamId,
                    MatchDate = DateTime.Today.AddDays(1).AddHours(19),
                    Format = "BO5",
                    ScoreA = 0,
                    ScoreB = 0,
                    Status = "Chưa đấu"
                }
            );

            context.SaveChanges();
        }
    }
}
