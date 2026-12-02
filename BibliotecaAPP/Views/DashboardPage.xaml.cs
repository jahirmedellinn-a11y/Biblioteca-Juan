namespace BibliotecaApp.Views;

public partial class DashboardPage : ContentPage
{
    public DashboardPage()
    {
        InitializeComponent();
    }

    private async void OnLibrosClicked(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new LibrosPage());
    }

    private async void OnUsuariosClicked(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new UsuarioPage());
    }

    private async void OnPrestamosClicked(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new PrestamoPage());
    }

    private async void OnReportesClicked(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new ReportesPage());
    }
}