using BaseballTeam.Application.Interfaces;
using BaseballTeam.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using BaseballTeam.Persistance;

public class BaseBallService : IBaseBallService
{
    private readonly BaseballTeam.Persistance.AppDbContext _context;

    public BaseBallService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Team>> GetTeamAsync(int year)
    {
        return await _context.Teams
        .Include(t => t.HomeGames) // <--- CARGA LOS JUEGOS
        .Include(t => t.AwayGames) // <--- CARGA LOS JUEGOS
        .Where(t => t.Year == year)
        .ToListAsync(); 
    
    // Al llegar aquí, 'GamesWins' se calculará solo porque ya tiene los datos de los juegos
    }

    public async Task<List<Team>> GetTeamAsync() => await _context.Teams.ToListAsync();

    // Este resolverá tu problema de TeamDetail.razor de un solo golpe
    public async Task<Team?> GetTeamByIdAsync(int id) 
    {
        return await _context.Teams.FindAsync(id);
    }
  
    // ... implementar los demás métodos (Players, Games)
    public async Task<List<Player>> GetPlayersAsync()
    {
        return await _context.Players.ToListAsync();
    }
     


    public async Task<List<Player>> GetPlayersByTeamAsync(int teamId)
    {
        return await _context.Players
            .Where(p => p.TeamId == teamId)
            .ToListAsync();
    }
    public async Task<List<Game>> GetGamesBdyYearAsync(int year)
    {
        return await _context.Games
        .Include(g => g.HomeTeam) // ¡Sin esto, no se verá el nombre local!
        .Include(g => g.AwayTeam) // ¡Sin esto, no se verá el nombre visitante!
        .Where(g => g.Date.Year == year)
        .OrderByDescending(g => g.Date)
        .ToListAsync();
    }

}