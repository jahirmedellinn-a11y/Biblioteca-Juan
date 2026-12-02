using BibliotecaApp.Models;
using BibliotecaApp.Services;

namespace BibliotecaApp.Views;

public partial class UsuarioPage : ContentPage
{
    private readonly DatabaseService _db = new();
    private Usuario? _usuarioEditando;

    public UsuarioPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await CargarUsuarios();
    }

    private async Task CargarUsuarios()
    {
        UsuariosView.ItemsSource = await _db.GetUsuariosAsync();
    }

    private async void OnGuardarClicked(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NombreEntry.Text))
        {
            await DisplayAlertAsync("Aviso", "Escribe un nombre", "OK");
            return;
        }

        var usuario = _usuarioEditando ?? new Usuario();
        usuario.Nombre = NombreEntry.Text.Trim();
        usuario.Correo = CorreoEntry.Text?.Trim() ?? string.Empty;
        usuario.Rol = string.IsNullOrWhiteSpace(RolEntry.Text) ? "Usuario" : RolEntry.Text.Trim();

        await _db.SaveUsuarioAsync(usuario);
        LimpiarFormulario();
        await CargarUsuarios();
    }

    private void OnEditarClicked(object? sender, EventArgs e)
    {
        if (sender is Button btn && btn.CommandParameter is Usuario usuario)
        {
            _usuarioEditando = usuario;
            NombreEntry.Text = usuario.Nombre;
            CorreoEntry.Text = usuario.Correo;
            RolEntry.Text = usuario.Rol;
            GuardarBtn.Text = "Actualizar";
        }
    }

    private async void OnEliminarClicked(object? sender, EventArgs e)
    {
        if (sender is Button btn && btn.CommandParameter is Usuario usuario)
        {
            bool confirmar = await DisplayAlertAsync("Confirmar", $"Eliminar a '{usuario.Nombre}'?", "Si", "No");
            if (!confirmar)
                return;

            await _db.DeleteUsuarioAsync(usuario);
            await CargarUsuarios();
        }
    }

    private void OnLimpiarClicked(object? sender, EventArgs e)
    {
        LimpiarFormulario();
    }

    private void LimpiarFormulario()
    {
        _usuarioEditando = null;
        NombreEntry.Text = string.Empty;
        CorreoEntry.Text = string.Empty;
        RolEntry.Text = string.Empty;
        GuardarBtn.Text = "Guardar";
    }
}