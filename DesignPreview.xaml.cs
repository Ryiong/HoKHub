using HoKHub.Theme;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace HoKHub
{
    /// <summary>
    /// Interaction logic for DesignPreview.xaml
    /// </summary>
    public partial class DesignPreview : Window
    {
        public DesignPreview()
        {
            InitializeComponent();
            UpdateThemeButton();

        }

        private void ThemeButton_Click(object sender, RoutedEventArgs e)
        {
            ThemeManager.Toggle();
            UpdateThemeButton();
        }

        private void UpdateThemeButton() =>
            ThemeButton.Content = ThemeManager.Current == AppTheme.Light
                ? "Chế độ tối"
                : "Chế độ sáng";
    }
}
