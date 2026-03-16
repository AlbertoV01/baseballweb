using BaseballTeam.Domain.Common;
using BaseballTeam.Domain.Entities;
using Microsoft.VisualBasic;


namespace BaseballTeam.Domain.Entities;
public class Team : BaseEntity
{
    public string Name { get; set; } = String.Empty;
    // ... tus otras propiedades ...
    required public string City  { get; set; }
    required public string Manager { get; set; }
    required public int Year { get; set; }
    // Relaciones: Un equipo participa en muchos juegos como local o visitante
    public List<Game> HomeGames { get; set; } = new();
    public List<Game> AwayGames { get; set; } = new();
    public List<Player> Players { get; set; } = new();

    // PROPIEDADES CALCULADAS (Aquí está la magia)
    // En lugar de un { get; set; }, usamos solo un get que calcula en tiempo real
    public int GamesWins => 
        HomeGames.Count(g => g.Finished && g.HomeRaces > g.AwayRaces) + 
        AwayGames.Count(g => g.Finished && g.AwayRaces > g.HomeRaces);

    public int GamesLoses => 
        HomeGames.Count(g => g.Finished && g.HomeRaces < g.AwayRaces) + 
        AwayGames.Count(g => g.Finished && g.AwayRaces < g.HomeRaces);

        public double PorcentajeVictorias => (GamesWins + GamesLoses) > 0 
        ? (double)GamesWins / (GamesWins + GamesLoses) 
        : 0;
}