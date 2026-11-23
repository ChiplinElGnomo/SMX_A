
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
            Estados.Mostrar_Estado(ventana_ayuda_login, Estados.CodigoEstado.EmptySlotError);
            return;
        }
        else if (string.IsNullOrWhiteSpace(email))
        {
            Estados.Mostrar_Estado(ventana_ayuda_login, Estados.CodigoEstado.UserError);
            return;
        }
        else if (string.IsNullOrWhiteSpace(password))
        {
            Estados.Mostrar_Estado(ventana_ayuda_login, Estados.CodigoEstado.PassError);
            return;
        }
        btn_login.IsEnabled = false;
        bool ok = await Firebasethings.IniciarSesionAsync(email, password);
        
        if (ok)
        {
            var Ventana_Principal_alumno = new Ventanas.VentanaPrincipal_alumno();
            Ventana_Principal_alumno.Activate();
            MainWindow.VentanaInicial.Close();
            
            
        }
        else
        {
            Estados.Mostrar_Estado(ventana_ayuda_login, Estados.CodigoEstado.ConnectionError);
        }
        
    }
}
