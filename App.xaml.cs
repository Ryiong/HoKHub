using HoKHub.Theme;
using System.Configuration;
using System.Data;
using System.Windows;

namespace HoKHub
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            HoKHub.Services.SeedData.Apply();
            base.OnStartup(e);
            ThemeManager.Initialize();
        }
    }

}
