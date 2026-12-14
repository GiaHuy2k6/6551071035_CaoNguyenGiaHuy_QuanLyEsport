using QLEsport.Models;

namespace QLEsport.Data
{
    public static class DatabaseInitializer
    {
        public static void Initialize()
        {
            using var context = new AppDbContext();
            context.Database.EnsureCreated();

            if (!context.Teams.Any())
            {
                SeedDefaultData(context);
            }
        }

        public static void ResetToSampleData()
        {
            using var context = new AppDbContext();
            context.Database.EnsureCreated();

            context.Matches.RemoveRange(context.Matches);
            context.Players.RemoveRange(context.Players);
            context.Teams.RemoveRange(context.Teams);
            context.SaveChanges();

            SeedDefaultData(context);
        }

        private static void SeedDefaultData(AppDbContext context)
        {
            var gam = new Team { TeamName = "GAM Esports", Tag = "GAM", Region = "VCS", Coach = "Archie" };
            var t1 = new Team { TeamName = "T1", Tag = "T1", Region = "LCK", Coach = "kkOma" };
            var geng = new Team { TeamName = "Gen.G", Tag = "GEN", Region = "LCK", Coach = "KIM" };
            var ts = new Team { TeamName = "Team Secret", Tag = "TS", Region = "VCS", Coach = "Naul" };
            var vke = new Team { TeamName = "Vikings Esports", Tag = "VKE", Region = "VCS", Coach = "SofM" };
            var blg = new Team { TeamName = "Bilibili Gaming", Tag = "BLG", Region = "LPL", Coach = "BigWei" };

            context.Teams.AddRange(gam, t1, geng, ts, vke, blg);
            context.SaveChanges();

            context.Players.AddRange(
                new Player { IGN = "Kiaya", FullName = "Trần Duy Sang", Role = "Top", Age = 24, TeamId = gam.TeamId },
                new Player { IGN = "Levi", FullName = "Đỗ Duy Khánh", Role = "Jungle", Age = 27, TeamId = gam.TeamId },
                new Player { IGN = "Emo", FullName = "Nguyễn Thái Vinh", Role = "Mid", Age = 20, TeamId = gam.TeamId },
                new Player { IGN = "EasyLove", FullName = "Hứa Thành An", Role = "ADC", Age = 25, TeamId = gam.TeamId },
                new Player { IGN = "Elio", FullName = "Phạm Thạch Nhân Băng", Role = "Support", Age = 24, TeamId = gam.TeamId },

                new Player { IGN = "Faker", FullName = "Lee Sang-hyeok", Role = "Mid", Age = 29, TeamId = t1.TeamId },
                new Player { IGN = "Oner", FullName = "Mun Hyeon-jun", Role = "Jungle", Age = 23, TeamId = t1.TeamId },
                new Player { IGN = "Gumayusi", FullName = "Lee Min-hyeong", Role = "ADC", Age = 23, TeamId = t1.TeamId },
                new Player { IGN = "Keria", FullName = "Ryu Min-seok", Role = "Support", Age = 23, TeamId = t1.TeamId },

                new Player { IGN = "Chovy", FullName = "Jeong Ji-hoon", Role = "Mid", Age = 24, TeamId = geng.TeamId },
                new Player { IGN = "Canyon", FullName = "Kim Geon-bu", Role = "Jungle", Age = 24, TeamId = geng.TeamId },

                new Player { IGN = "Eddie", FullName = "Hoàng Công Nghĩa", Role = "ADC", Age = 22, TeamId = ts.TeamId },
                new Player { IGN = "Kati", FullName = "Đặng Thanh Phê", Role = "Mid", Age = 26, TeamId = vke.TeamId },
                new Player { IGN = "Bin", FullName = "Chen Ze-bin", Role = "Top", Age = 23, TeamId = blg.TeamId }
            );

            context.Matches.AddRange(
                new Match
                {
                    TeamAId = gam.TeamId,
                    TeamBId = ts.TeamId,
                    MatchDate = DateTime.Today.AddDays(-4).AddHours(17),
                    Format = "BO3",
                    ScoreA = 2,
                    ScoreB = 1,
                    Status = "Đã kết thúc"
                },
                new Match
                {
                    TeamAId = t1.TeamId,
                    TeamBId = blg.TeamId,
                    MatchDate = DateTime.Today.AddDays(-3).AddHours(19),
                    Format = "BO5",
                    ScoreA = 3,
                    ScoreB = 2,
                    Status = "Đã kết thúc"
                },
                new Match
                {
                    TeamAId = geng.TeamId,
                    TeamBId = vke.TeamId,
                    MatchDate = DateTime.Today.AddDays(-2).AddHours(16),
                    Format = "BO3",
                    ScoreA = 2,
                    ScoreB = 0,
                    Status = "Đã kết thúc"
                },
                new Match
                {
                    TeamAId = gam.TeamId,
                    TeamBId = vke.TeamId,
                    MatchDate = DateTime.Today.AddDays(-1).AddHours(18),
                    Format = "BO3",
                    ScoreA = 2,
                    ScoreB = 0,
                    Status = "Đã kết thúc"
                },
                new Match
                {
                    TeamAId = t1.TeamId,
                    TeamBId = geng.TeamId,
                    MatchDate = DateTime.Today.AddDays(-1).AddHours(20),
                    Format = "BO3",
                    ScoreA = 1,
                    ScoreB = 2,
                    Status = "Đã kết thúc"
                },
                new Match
                {
                    TeamAId = blg.TeamId,
                    TeamBId = ts.TeamId,
                    MatchDate = DateTime.Today.AddHours(15),
                    Format = "BO3",
                    ScoreA = 1,
                    ScoreB = 1,
                    Status = "Đang đấu"
                },
                new Match
                {
                    TeamAId = gam.TeamId,
                    TeamBId = t1.TeamId,
                    MatchDate = DateTime.Today.AddDays(1).AddHours(19),
                    Format = "BO5",
                    ScoreA = 0,
                    ScoreB = 0,
                    Status = "Chưa đấu"
                },
                new Match
                {
                    TeamAId = vke.TeamId,
                    TeamBId = ts.TeamId,
                    MatchDate = DateTime.Today.AddDays(2).AddHours(17),
                    Format = "BO3",
                    ScoreA = 0,
                    ScoreB = 0,
                    Status = "Chưa đấu"
                }
            );

            context.SaveChanges();
        }
    }
}
