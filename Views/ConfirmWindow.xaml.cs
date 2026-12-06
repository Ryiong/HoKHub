using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace HoKHub.Views
{
    public partial class ConfirmWindow : Window
    {
        private ConfirmWindow(string title, string message, string okText, bool infoOnly)
        {
            InitializeComponent();
            Card.Header = title;
            MessageText.Text = message;
            OkButton.Content = okText;
            if (infoOnly)
            {
                CancelButton.Visibility = Visibility.Collapsed;
                Grid.SetColumn(OkButton, 0);
                Grid.SetColumnSpan(OkButton, 3);
                OkButton.Style = (Style)FindResource("PrimaryButtonStyle");
                PreviewKeyDown += (_, e) => { if (e.Key == Key.Escape) Close(); };
            }
        }

        public static bool Ask(Window owner, string title, string message, string okText = "Xóa") =>
            new ConfirmWindow(title, message, okText, false) { Owner = owner }.ShowDialog() == true;

        public static void Info(Window owner, string title, string message, string okText = "Đóng") =>
            new ConfirmWindow(title, message, okText, true) { Owner = owner }.ShowDialog();

        private void Ok_Click(object sender, RoutedEventArgs e) => DialogResult = true;

        private void Drag(object sender, MouseButtonEventArgs e)
        {
            if (e.ButtonState == MouseButtonState.Pressed && e.OriginalSource is not System.Windows.Controls.Primitives.ButtonBase)
                DragMove();
        }
    }
}