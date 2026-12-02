using BibliotecaApp.Services;

namespace BibliotecaApp.Views;

public partial class ReportesPage : ContentPage
{
    private readonly DatabaseService _db = new();

    public ReportesPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await CargarReportes();
    }

    private async Task CargarReportes()
    {
        var libros = await _db.GetLibrosAsync();
        var usuarios = await _db.GetUsuariosAsync();
        var prestamos = await _db.GetPrestamosAsync();

        int totalLibros = libros.Count;
        int disponibles = libros.Count(l => l.Disponible);
        int prestadosLibros = totalLibros - disponibles;
        int totalUsuarios = usuarios.Count;
        int activos = prestamos.Count(p => p.FechaDevolucion is null);
        int totalPrestamos = prestamos.Count;

        TotalLibrosLabel.Text = $"Total de libros: {totalLibros}";
        DisponiblesLabel.Text = $"Libros disponibles: {disponibles}";
        PrestadosLibrosLabel.Text = $"Libros prestados: {prestadosLibros}";
        TotalUsuariosLabel.Text = $"Total de usuarios: {totalUsuarios}";
        PrestamosActivosLabel.Text = $"Prestamos activos: {activos}";
        TotalPrestamosLabel.Text = $"Total de prestamos: {totalPrestamos}";
    }

    private async void OnActualizarClicked(object? sender, EventArgs e)
    {
        await CargarReportes();
    }
}