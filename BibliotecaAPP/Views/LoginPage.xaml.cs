namespace BibliotecaApp.Views;

public partial class LoginPage : ContentPage
{
    public LoginPage()
    {
        InitializeComponent();
    }

    private async void OnLoginClicked(object? sender, EventArgs e)
    {
        if (UsuarioEntry.Text == "admin" && PasswordEntry.Text == "1234")
        {
            await Navigation.PushAsync(new DashboardPage());
        }
        else
        {
            await DisplayAlertAsync("Error", "Credenciales incorrectas", "OK");
        }
    }
}