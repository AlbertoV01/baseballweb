using BaseballTeam.Domain.Common;

namespace BaseballTeam.Domain.Entities;

public class Game : BaseEntity
{
    public DateTime Date { get; set; }
    public string Status { get; set; } = String.Empty;
//Se usa los id para la base de datos y el objeto para la logica

    public int HomeTeamId { get; set; }
    public Team HomeTeam { get; set; } = null!;

    public int AwayTeamId { get; set; }
    public Team AwayTeam { get; set; } = null!;

    public int HomeRaces { get; set; }
    public int AwayRaces { get; set; }

    public bool Finished { get; set; }

    public Team? Winner => Finished
    ? (HomeRaces > AwayRaces ? HomeTeam : AwayTeam) : null; 



}