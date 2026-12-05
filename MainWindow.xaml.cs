using HoKHub.Theme;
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

namespace HoKHub
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MaximizeHelper.Attach(this);
            ThemeSwitch.IsChecked = ThemeManager.Current == AppTheme.Dark;
        }

        private void ThemeSwitch_Click(object sender, RoutedEventArgs e)
        {
            ThemeManager.Toggle();
        }
    }
}