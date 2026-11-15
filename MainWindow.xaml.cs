using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace SMX_A
{
    
    public sealed partial class MainWindow : Window
    {
        private static Frame _frame = null!;
        public static MainWindow VentanaInicial { get; private set; } = null!;
        public MainWindow()
        {
            this.InitializeComponent();
            
            VentanaInicial = this;
            _frame = FrameContenido;
            _frame.Navigate(typeof(Page_Intro));
            this.AppWindow.Resize(new Windows.Graphics.SizeInt32(450, 600)); //Define el tamaño de la ventana
            if (this.AppWindow.Presenter is Microsoft.UI.Windowing.OverlappedPresenter presenter)
            {
                presenter.IsResizable = false; //Que la ventana no se pueda cambiar de tamaño
                presenter.IsMaximizable = false; //Que la ventana no se pueda maximizar

                
            }
           
        }
        public static void Cambiar_Pagina(Type pagina, object? parametro = null)
        {
            _frame.Navigate(pagina, parametro);
        }
        
    }
}
