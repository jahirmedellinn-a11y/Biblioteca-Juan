using SQLite;

namespace BibliotecaApp.Models;

public class Prestamo
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    public int IdLibro { get; set; }
    public int IdUsuario { get; set; }
    public DateTime FechaPrestamo { get; set; } = DateTime.Now;
    public DateTime? FechaDevolucion { get; set; }
}