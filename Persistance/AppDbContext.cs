using Microsoft.EntityFrameworkCore;
using BaseballTeam.Domain.Entities;
namespace BaseballTeam.Persistance;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // Aquí defines las tablas
    public DbSet<Team> Teams { get; set; }
    public DbSet<Player> Players { get; set; }
    public DbSet<Game> Games { get; set; }

   
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {

    base.OnModelCreating(modelBuilder);

    modelBuilder.Entity<Player>()
            .HasOne(p => p.Team)            // El jugador tiene un Equipo
            .WithMany(t => t.Players)       // El equipo tiene muchos Jugadores
            .HasForeignKey(p => p.TeamId);

            modelBuilder.Entity<Game>()
    .HasOne(g => g.HomeTeam)
    .WithMany(t => t.HomeGames)
    .HasForeignKey(g => g.HomeTeamId)
    .OnDelete(DeleteBehavior.Restrict);

modelBuilder.Entity<Game>()
    .HasOne(g => g.AwayTeam)
    .WithMany(t => t.AwayGames)
    .HasForeignKey(g => g.AwayTeamId)
    .OnDelete(DeleteBehavior.Restrict);

    // Sembrando datos para la tabla Teams
    modelBuilder.Entity<Team>().HasData(
        // Temporada 2026
        new Team { Id = 20261, Name = "Padres", City = "San Diego", Manager = "Mike Shildt", Year = 2026 },
        new Team { Id = 20262, Name = "Dodgers", City = "Los Angeles", Manager = "Dave Roberts", Year = 2026 },

        // Temporada 2025
        new Team { Id = 20251, Name = "Padres", City = "San Diego", Manager = "Mike Shildt", Year = 2025 },
        new Team { Id = 20252, Name = "Dodgers", City = "Los Angeles", Manager = "Dave Roberts",  Year = 2025 },

        // Temporada 2024
        new Team { Id = 20241, Name = "Boston Red Sox", City = "Boston", Manager = "Alex Cora",  Year = 2024 },
        new Team { Id = 20242, Name = "Blue Jays", City = "Toronto", Manager = "John Schneider", Year = 2024 }
    );
    


    modelBuilder.Entity<Player>().HasData(
        //Temporada 2026
        new Player { Id = 20261, Name = "Othani", LastName="Shoei", BattingAverage=33, Position=Player.FieldPosition.Pitcher, TshirtNumber=33, TeamId=20262},
        //TEMPORADA 2024
        new Player { Id = 20242, Name = "Arozarena", LastName="Randy", BattingAverage=33, Position=Player.FieldPosition.Pitcher, TshirtNumber=33, TeamId=20242}




    );

    modelBuilder.Entity<Game>().HasData(
    new Game { 
        Id = 1, 
        HomeTeamId = 20261, // Padres
        AwayTeamId = 20262, // Dodgers
        HomeRaces = 5, 
        AwayRaces = 2, 
        Date = new DateTime(2026, 06,12), 
        Finished = true,
        Status = "Finalizado"
    },
     new Game { 
        Id = 2, 
        HomeTeamId = 20261, // Padres
        AwayTeamId = 20262, // Dodgers
        HomeRaces = 5, 
        AwayRaces = 10, 
        Date = new DateTime(2026, 06,8), 
        Finished = true,
        Status = "Finalizado"
    },
    new Game { 
        Id = 3, 
        HomeTeamId = 20241, // Red Sox
        AwayTeamId = 20242, // Blue Jays
        HomeRaces = 1, 
        AwayRaces = 10, 
        Date = new DateTime(2024, 05, 12), 
        Finished = true,
        Status = "Finalizado"
    }
   
);
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // Esto evita que la app truene por la advertencia que mencionaste
        optionsBuilder.ConfigureWarnings(w => 
            w.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.PendingModelChangesWarning));
    }

 
}