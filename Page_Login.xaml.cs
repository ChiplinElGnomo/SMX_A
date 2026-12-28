
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;




namespace SMX_A;


public sealed partial class Page_Login : Page
{
    public Page_Login()
    {
        InitializeComponent();
    }
    private async void BtnIniciarSesion_Click(object sender, RoutedEventArgs e)
    {
        string email = TextBox_user_login.Text.Trim();
        string password = TextBox_pass_login.Password;

        if (string.IsNullOrWhiteSpace(email) && string.IsNullOrWhiteSpace(password))
        {
            ModalEstado.Mostrar(CodigoEstado.UsuarioYPasswordVacios);
            return;
        }
        else if (string.IsNullOrWhiteSpace(email))
        {
            ModalEstado.Mostrar(CodigoEstado.UsuarioVacio);
            return;
        }
        else if (string.IsNullOrWhiteSpace(password))
        {
            ModalEstado.Mostrar(CodigoEstado.PasswordVacia);
            return;
        }
        btn_login.IsEnabled = false;
        Resultado login = await Firebasethings.IniciarSesionAsync(email, password);

        if (login.Ok)
        {
            var Ventana_Principal_Admin = new Ventanas.VentanaPrincipal_admin();
            Ventana_Principal_Admin.Activate();
            MainWindow.VentanaInicial.Close();
        }
        else
        {
            btn_login.IsEnabled = true; // lo reactivamos para poder reintentar
            ModalEstado.Mostrar(login.Error ?? CodigoEstado.ErrorDesconocido);
        }
    }
}
