using BibliotecaApp.Models;
using BibliotecaApp.Services;

namespace BibliotecaApp.Views;

public partial class LibrosPage : ContentPage
{
    private readonly DatabaseService _db = new();
    private Libro? _libroEditando;

    public LibrosPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await CargarLibros();
    }

    private async Task CargarLibros()
    {
        LibrosView.ItemsSource = await _db.GetLibrosAsync();
    }

    private async void OnGuardarClicked(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(TituloEntry.Text))
        {
            await DisplayAlertAsync("Aviso", "Escribe un titulo", "OK");
            return;
        }

        var libro = _libroEditando ?? new Libro();
        libro.Titulo = TituloEntry.Text.Trim();
        libro.Autor = AutorEntry.Text?.Trim() ?? string.Empty;
        libro.Categoria = CategoriaEntry.Text?.Trim() ?? string.Empty;

        await _db.SaveLibroAsync(libro);
        LimpiarFormulario();
        await CargarLibros();
    }

    private void OnEditarClicked(object? sender, EventArgs e)
    {
        if (sender is Button btn && btn.CommandParameter is Libro libro)
        {
            _libroEditando = libro;
            TituloEntry.Text = libro.Titulo;
            AutorEntry.Text = libro.Autor;
            CategoriaEntry.Text = libro.Categoria;
            GuardarBtn.Text = "Actualizar";
        }
    }

    private async void OnEliminarClicked(object? sender, EventArgs e)
    {
        if (sender is Button btn && btn.CommandParameter is Libro libro)
        {
            bool confirmar = await DisplayAlertAsync("Confirmar", $"Eliminar '{libro.Titulo}'?", "Si", "No");
            if (!confirmar)
                return;

            await _db.DeleteLibroAsync(libro);
            await CargarLibros();
        }
    }

    private void OnLimpiarClicked(object? sender, EventArgs e)
    {
        LimpiarFormulario();
    }

    private void LimpiarFormulario()
    {
        _libroEditando = null;
        TituloEntry.Text = string.Empty;
        AutorEntry.Text = string.Empty;
        CategoriaEntry.Text = string.Empty;
        GuardarBtn.Text = "Guardar";
    }
}