namespace BaseballTeam.Application.Interfaces;
using BaseballTeam.Domain.Entities;

public interface IBaseBallService
{
    Task<List<Player>> GetPlayersAsync();
    Task<List<Team>> GetTeamAsync();
    Task<List<Team>> GetTeamAsync(int year);
    Task<List<Player>> GetPlayersByTeamAsync(int teamId);
    Task<Team?> GetTeamByIdAsync(int id) ;

    Task<List<Game>> GetGamesBdyYearAsync(int year);
    
}

    
