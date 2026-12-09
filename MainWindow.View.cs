using System.Windows;

namespace HoKHub
{
    public partial class MainWindow
    {
        private bool _panelHidden;
        private GridLength _panelHeight;  
        private GridLength _previewHeight;

        private void TogglePanel_Click(object sender, RoutedEventArgs e)
        {
            _panelHidden = !_panelHidden;

            if (_panelHidden)
            {
                _panelHeight = PanelRow.Height;
                _previewHeight = PreviewRow.Height;

                PanelRow.Height = new GridLength(0);
                PreviewRow.Height = new GridLength(1, GridUnitType.Star);
                UI.Visibility = Visibility.Collapsed;
            }
            else
            {
                PanelRow.Height = _panelHeight;
                PreviewRow.Height = _previewHeight;
                UI.Visibility = Visibility.Visible;
            }

            TogglePanelButton.Content = _panelHidden ? "Hiện bảng điều khiển" : "Ẩn bảng điều khiển";
        }
    }
}