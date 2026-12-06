using System;
using System.IO;
using System.Linq;
using System.Windows;
using HoKHub.Views;
using Microsoft.Win32;

namespace HoKHub
{
    public partial class MainWindow
    {
        private void Export_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new SaveFileDialog
            {
                Title = "Lưu ảnh ban/pick",
                Filter = "Ảnh PNG|*.png",
                DefaultExt = ".png",
                AddExtension = true,
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures),
                FileName = SafeFileName($"{BanPick.State.TeamA} vs {BanPick.State.TeamB}")
            };
            if (dialog.ShowDialog(this) != true) return;

            try
            {
                BanPick.ExportPng(dialog.FileName);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                MessageBox.Show(this, ex.Message, "Không lưu được ảnh");
                return;
            }

            ConfirmWindow.Info(this, "Xuất ảnh thành công",
                $"Đã lưu ảnh 1920×1080:\n{Path.GetFileName(dialog.FileName)}");
        }

        private static string SafeFileName(string name)
        {
            var invalid = Path.GetInvalidFileNameChars();
            return new string(name.Where(c => !invalid.Contains(c)).ToArray());
        }
    }
}