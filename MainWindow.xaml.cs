using HoKHub.Models;
using HoKHub.Services;
using HoKHub.Views;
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
        private readonly Database _database = new();
        public MainWindow()
        {
            InitializeComponent();
            MaximizeHelper.Attach(this);
            ThemeSwitch.IsChecked = ThemeManager.Current == AppTheme.Dark;

            var db = new Database();

            if (db.GetHeroes().Count == 0)
            {
                db.AddHero("Phi Lệ", HeroRole.Fighter, "E:/0_Ryiong/Downloads/908be021e4f5e9db5617477dd5c602f5.jpg", "E:/0_Ryiong/Downloads/632.jpg");
            }
        }

        private void ThemeSwitch_Click(object sender, RoutedEventArgs e)
        {
            ThemeManager.Toggle();
        }

        private void AddHeroButton_Click(object sender, RoutedEventArgs e)
        {
            var window = new AddHeroWindow(_database) { Owner = this };
            if (window.ShowDialog() == true)
            {
                System.Diagnostics.Debug.WriteLine($"Số tướng: {_database.GetHeroes().Count}");
            }
        }

        private void AddBackgroundButton_Click(object sender, RoutedEventArgs e)
        {
            var window = new AddBackgroundWindow(_database) { Owner = this };
            if (window.ShowDialog() == true)
            {
                System.Diagnostics.Debug.WriteLine($"Số background: {_database.GetBackgrounds().Count}");
            }
        }
    }
}