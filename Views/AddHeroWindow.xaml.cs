using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using HoKHub.Models;
using HoKHub.Services;
using Microsoft.Data.Sqlite;
using Microsoft.Win32;

namespace HoKHub.Views
{
    public partial class AddHeroWindow : Window
    {
        private static readonly string[] Extensions = { ".png", ".jpg", ".jpeg", ".webp", ".bmp" };

        private readonly Database _database;
        private string? _avatarPath;
        private string? _splashPath;

        public AddHeroWindow(Database database)
        {
            InitializeComponent();
            _database = database;
            Loaded += (_, _) => NameBox.Focus();
        }

        private void PickImage_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog { Filter = "Ảnh|*.png;*.jpg;*.jpeg;*.webp;*.bmp" };
            if (dialog.ShowDialog(this) == true)
                SetImage((Button)sender, dialog.FileName);
        }

        private void Image_DragOver(object sender, DragEventArgs e)
        {
            e.Effects = e.Data.GetDataPresent(DataFormats.FileDrop)
                ? DragDropEffects.Copy
                : DragDropEffects.None;
            e.Handled = true;
        }

        private void Image_Drop(object sender, DragEventArgs e)
        {
            if (e.Data.GetData(DataFormats.FileDrop) is string[] files && files.Length > 0)
                SetImage((Button)sender, files[0]);
            e.Handled = true;
        }

        private void SetImage(Button target, string path)
        {
            if (!Extensions.Contains(Path.GetExtension(path).ToLowerInvariant()))
            {
                ShowError("Chỉ hỗ trợ ảnh PNG, JPG, WEBP và BMP.");
                return;
            }

            bool isAvatar = target == AvatarButton;
            try
            {
                var image = ImageLoader.Load(path, isAvatar ? 256 : 640);
                if (isAvatar)
                {
                    _avatarPath = path;
                    AvatarPreview.Source = image;
                    AvatarHint.Visibility = Visibility.Collapsed;
                }
                else
                {
                    _splashPath = path;
                    SplashPreview.Source = image;
                    SplashHint.Visibility = Visibility.Collapsed;
                }
                ErrorBox.Visibility = Visibility.Collapsed;
            }
            catch (Exception ex) when (ex is IOException or NotSupportedException or UnauthorizedAccessException)
            {
                ShowError("Không đọc được ảnh này.");
            }
        }

        private HeroRole SelectedRoles() => RolePanel.Children
            .OfType<CheckBox>()
            .Where(box => box.IsChecked == true)
            .Aggregate(HeroRole.None, (roles, box) => roles | Enum.Parse<HeroRole>((string)box.Tag));

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameBox.Text))
                ShowError("Hãy nhập tên tướng.");
            else if (SelectedRoles() == HeroRole.None)
                ShowError("Hãy chọn ít nhất một vai trò.");
            else if (_avatarPath is null || _splashPath is null)
                ShowError("Hãy chọn đủ ảnh đại diện và ảnh splash.");
            else
            {
                try
                {
                    _database.AddHero(NameBox.Text, SelectedRoles(), _avatarPath, _splashPath);
                    DialogResult = true;
                }
                catch (Exception ex) when (ex is InvalidOperationException or IOException
                                              or UnauthorizedAccessException or SqliteException)
                {
                    ShowError(ex.Message);
                }
            }
        }

        private void ShowError(string message)
        {
            ErrorText.Text = message;
            ErrorBox.Visibility = Visibility.Visible;
        }
    }
}