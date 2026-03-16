/* using BaseballTeam.Application.Interfaces;
using BaseballTeam.Domain.Entities;

public class BaseBallMockService : IBaseBallService
{
    public async Task<List<Player>> GetPlayersAsync()
    {
        await Task.Delay(500);

        return new List<Player>
        {
            new Player { Id = 1, Name = "Fernando", LastName = "Tatis", TshirtNumber = 23, Position = Player.FieldPosition.RightField, BattingAverage = .285  },
            new Player { Id = 2, Name = "Shohei", LastName = "Ohtani", TshirtNumber = 17, Position = Player.FieldPosition.Pitcher, BattingAverage = .304 },
            new Player { Id = 3, Name = "Randy", LastName = "Arozarena", TshirtNumber = 56, Position = Player.FieldPosition.LeftField, BattingAverage = .254 }
        };
    }

    public async Task<List<Team>> GetTeamAsync()
    {
        Console.WriteLine($"---> El Servicio recibió el año: ");

        await Task.Delay(500);
        return new List<Team>
        {
            new Team { Id = 1, Name = "Padres", City = "San Diego", Manager = "Mike Shildt", GamesWins=92, GamesLoses=70, JuegosAtras=0},
            new Team { Id = 2, Name = "Dodgers", City = "Los Angeles", Manager = "Dave Roberts", GamesWins=90, GamesLoses=72 , JuegosAtras=2.0}
        };
    }

    public async Task<List<Game>> GetRecentlyGamesAsync()
    {
        await Task.Delay(500);
        return new List<Game>();
    }

    public async Task<List<Team>> GetTeamAsync(int year)
    {
        await Task.Delay(300);

        Console.WriteLine($"---> El Servicio recibió el año: {year}");

        if (year == 2025)
        {
            return new List<Team> {
            new Team { Id = 1, Name = "EQUIPO 2025", City = "TEST", GamesWins = 1, GamesLoses = 1 }
        };
        }
        if (year == 2024)
        {
            return new List<Team> {
            new Team { Id = 1, Name = "EQUIPO 2024", City = "TEST", GamesWins = 99, GamesLoses = 0 }
        };
        }

        return new List<Team> {
        new Team { Id = 1, Name = "Default 2026", City = "SD", GamesWins = 50, GamesLoses = 50 }
    };
    }

} */