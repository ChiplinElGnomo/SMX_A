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


public sealed partial class Page_Intro : Page
{
    public Page_Intro()
    {
        InitializeComponent();
    }
    private void BtnAdmin_Click(object sender, RoutedEventArgs e)
    {
        MainWindow.Cambiar_Pagina(typeof(Page_Login));
    }
    private void BtnAlumno_Click(object sender, RoutedEventArgs e)
    {
        var Ventana_Principal_Alumno = new Ventanas.VentanaPrincipal_alumno();
        Ventana_Principal_Alumno.Activate();
        MainWindow.VentanaInicial.Close();
    }
}
