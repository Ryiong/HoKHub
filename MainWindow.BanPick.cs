using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;

namespace HoKHub
{
    public partial class MainWindow
    {
        private void BanCount_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (BanPick == null) return;
            if (BanCountBox.SelectedItem is ComboBoxItem { Content: string text } &&
                int.TryParse(text, out int count))
                BanPick.State.SetBanCount(count);
        }

        private void TeamName_Changed(object sender, TextChangedEventArgs e)
        {
            if (BanPick == null) return;
            var box = (TextBox)sender;
            if ((string)box.Tag == "A") BanPick.State.TeamA = box.Text;
            else BanPick.State.TeamB = box.Text;
        }

        private void HeroDisplay_Selected(object sender, SelectionChangedEventArgs e)
        {
            if (HeroDisplay.SelectedItem is not CardItem item) return;

            var state = BanPick.State;
            if (state.Active is { } slot)
            {
                var image = slot.IsBan
                    ? Thumbnail(item.File, 192)
                    : Thumbnail(item.Splash, 480);
                state.Assign(item.Name, image);
            }
            HeroDisplay.SelectedItem = null;
        }

        private void BackgroundDisplay_Selected(object sender, SelectionChangedEventArgs e)
        {
            if (BackgroundDisplay.SelectedItem is not CardItem { File.Length: > 0 } item) return;
            try
            {
                BanPick.State.BackgroundImage =
                    ImageLoaderFull(_database.GetImagePath(item.File));
            }
            catch (Exception ex) when (ex is IOException or NotSupportedException or UnauthorizedAccessException)
            {
                MessageBox.Show(this, "Không đọc được ảnh background này.", "Lỗi ảnh");
            }
        }

        private static System.Windows.Media.ImageSource ImageLoaderFull(string path) =>
            HoKHub.Services.ImageLoader.Load(path, 1920);
    }
}