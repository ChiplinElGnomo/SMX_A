using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using SMX_A.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;



namespace SMX_A.Ventanas.Modales
{
    public sealed partial class ModalActividad : UserControl
    {
        public event EventHandler? Cerrar;
        public ModalActividad()
        {
            InitializeComponent();
        }
        private void Cerrar_Click(object sender, RoutedEventArgs e)
        {
            Cerrar?.Invoke(this, EventArgs.Empty);
        }


    }

}
