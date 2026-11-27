using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;
using static System.Runtime.InteropServices.JavaScript.JSType;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace SMX_A.Ventanas.Modales
{
    public sealed partial class Modal_Añadir : UserControl
    {
        public event EventHandler? Cerrar;
        public Modal_Añadir()
        {
            InitializeComponent();
        }
        private void Cerrar_Click(object sender, RoutedEventArgs e)
        {
            Cerrar?.Invoke(this, EventArgs.Empty);
        }
    }
}
