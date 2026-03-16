using BaseballTeam.Domain.Common;
namespace BaseballTeam.Domain.Entities;
 public class Player:BaseEntity
{
    public required string Name { get; set; }
    public required string LastName { get; set; }
    public int TshirtNumber { get; set; }
    public FieldPosition Position { get; set; }
    public double BattingAverage { get; set; }

    public string FullName => $"{Name} {LastName}";




    public enum FieldPosition
    {
        Pitcher, 
        Catcher, 
        FirstBase, 
        SecondBase, 
        ThirdBase,
        ShortStop, 
        LeftField, 
        CenterField, 
        RightField, 
        HitterDesigned
    }


// --- RELACIÓN ---
    // Esta propiedad crea la columna TeamId en la base de datos
    public int TeamId { get; set; } 
    
    // Propiedad de navegación (para acceder a los datos del equipo desde el jugador)
    public Team? Team { get; set; }




}