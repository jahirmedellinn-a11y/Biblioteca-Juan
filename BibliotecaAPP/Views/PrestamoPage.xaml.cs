using BibliotecaApp.Models;
using BibliotecaApp.Services;

namespace BibliotecaApp.Views;

public partial class PrestamoPage : ContentPage
{
    private readonly DatabaseService _db = new();

    public class PrestamoItem : Prestamo
    {
        public bool DevueltoVisible => FechaDevolucion is null;
    }

    public PrestamoPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await CargarDatos();
    }

    private async Task CargarDatos()
    {
        var libros = await _db.GetLibrosAsync();
        LibroPicker.ItemsSource = libros.Where(l => l.Disponible).ToList();
        LibroPicker.SelectedIndex = -1;

        var usuarios = await _db.GetUsuariosAsync();
        UsuarioPicker.ItemsSource = usuarios;
        UsuarioPicker.SelectedIndex = -1;

        var prestamos = await _db.GetPrestamosAsync();
        PrestamosView.ItemsSource = prestamos
            .OrderByDescending(p => p.Id)
            .Select(p => new PrestamoItem
            {
                Id = p.Id,
                IdLibro = p.IdLibro,
                IdUsuario = p.IdUsuario,
                FechaPrestamo = p.FechaPrestamo,
                FechaDevolucion = p.FechaDevolucion
            })
            .ToList();
    }

    private async void OnPrestarClicked(object? sender, EventArgs e)
    {
        if (LibroPicker.SelectedItem is not Libro libro || UsuarioPicker.SelectedItem is not Usuario usuario)
        {
            await DisplayAlertAsync("Aviso", "Selecciona un libro disponible y un usuario", "OK");
            return;
        }

        await _db.CrearPrestamoAsync(libro.Id, usuario.Id);
        await CargarDatos();
    }

    private async void OnDevolverClicked(object? sender, EventArgs e)
    {
        if (sender is Button btn && btn.CommandParameter is Prestamo prestamo)
        {
            await _db.DevolverPrestamoAsync(prestamo);
            await CargarDatos();
        }
    }
}