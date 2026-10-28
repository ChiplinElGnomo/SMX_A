using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;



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
        /*bool ok = await Firebasethings.IniciarSesionAsync(email, password);
        
        if (ok)
        {
            var Ventana_Principal = new VentanaPrincipal();
            Ventana_Principal.Activate();
            var MainWindow = new MainWindow();
            MainWindow.Close();
            
            
        }
        else
        {
            Estados.Mostrar_Estado(ventana_ayuda_login, Estados.CodigoEstado.ConnectionError);
        }
        */
    }
}
