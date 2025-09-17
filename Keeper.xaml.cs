using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace KoishiKeys_WPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class Keeper : System.Windows.Window
    {
        public Keeper()
        {
            InitializeComponent();
            
        }

        //public void Button_Click(object sender, RoutedEventArgs e)
        //{
            
            //foreach (Window item in Application.Current.Windows)
            //{
            //    if (item is KeyViewer) return;
            //    else
            //    {
                    
            //    }
            //}

        //}

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            var KeyViewer = new KeyViewer();
            KeyViewer.Show();
            this.Hide();
        }

        private void NotifyIcon_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}