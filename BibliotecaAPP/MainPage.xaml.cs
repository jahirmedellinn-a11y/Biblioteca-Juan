using BibliotecaApp.Models;
using BibliotecaApp.Services;

namespace BibliotecaAPP
{
    public partial class MainPage : ContentPage
    {
        private readonly DatabaseService _dbService = new();

        public MainPage()
        {
            InitializeComponent();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            try
            {
                await CargarLibrosAsync();
            }
            catch (Exception ex)
            {
                await MostrarErrorAsync(ex);
            }
        }

        private async Task CargarLibrosAsync()
        {
            var libros = await _dbService.GetLibrosAsync();
            LibrosView.ItemsSource = libros;
        }

        public async void OnGuardarClicked(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TituloEntry.Text) || string.IsNullOrWhiteSpace(AutorEntry.Text))
            {
                await DisplayAlertAsync("Aviso", "Escribe al menos el título y el autor.", "OK");
                return;
            }

            var libro = new Libro
            {
                Titulo = TituloEntry.Text.Trim(),
                Autor = AutorEntry.Text.Trim(),
                Categoria = string.IsNullOrWhiteSpace(CategoriaEntry.Text) ? "General" : CategoriaEntry.Text.Trim(),
                Disponible = true
            };

            try
            {
                await _dbService.SaveLibroAsync(libro);

                TituloEntry.Text = string.Empty;
                AutorEntry.Text = string.Empty;
                CategoriaEntry.Text = string.Empty;

                await CargarLibrosAsync();
            }
            catch (Exception ex)
            {
                await MostrarErrorAsync(ex);
            }
        }

        public async void OnToggleDisponibleClicked(object? sender, EventArgs e)
        {
            if (sender is Button btn && btn.CommandParameter is Libro libro)
            {
                try
                {
                    libro.Disponible = !libro.Disponible;
                    await _dbService.SaveLibroAsync(libro);
                    await CargarLibrosAsync();
                }
                catch (Exception ex)
                {
                    await MostrarErrorAsync(ex);
                }
            }
        }

        private async Task MostrarErrorAsync(Exception ex)
        {
            await DisplayAlertAsync(
                "Error",
                $"No se pudo acceder a la base de datos: {ex.Message}",
                "OK");
        }
    }
}