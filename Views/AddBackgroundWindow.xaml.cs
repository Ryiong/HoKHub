using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media.Imaging;
using HoKHub.Services;
using Microsoft.Data.Sqlite;
using Microsoft.Win32;

namespace HoKHub.Views
{
    public partial class AddBackgroundWindow : Window
    {
        private static readonly string[] Extensions = { ".png", ".jpg", ".jpeg", ".webp", ".bmp" };

        private readonly Database _database;
        private string? _imagePath;

        public AddBackgroundWindow(Database database)
        {
            InitializeComponent();
            _database = database;
            Loaded += (_, _) => NameBox.Focus();
        }

        private void PickImage_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog { Filter = "Ảnh|*.png;*.jpg;*.jpeg;*.webp;*.bmp" };
            if (dialog.ShowDialog(this) == true)
                SetImage(dialog.FileName);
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
                SetImage(files[0]);
            e.Handled = true;
        }

        private void SetImage(string path)
        {
            if (!Extensions.Contains(Path.GetExtension(path).ToLowerInvariant()))
            {
                ShowError("Chỉ hỗ trợ ảnh PNG, JPG, WEBP và BMP.");
                return;
            }

            try
            {
                ImagePreview.Source = ImageLoader.Load(path, 960);
                SizeText.Text = ReadSize(path);
                _imagePath = path;
                ImageHint.Visibility = Visibility.Collapsed;
                ErrorBox.Visibility = Visibility.Collapsed;

                if (string.IsNullOrWhiteSpace(NameBox.Text))
                    NameBox.Text = Path.GetFileNameWithoutExtension(path);
            }
            catch (Exception ex) when (ex is IOException or NotSupportedException or UnauthorizedAccessException)
            {
                ShowError("Không đọc được ảnh này.");
            }
        }
        private static string ReadSize(string path)
        {
            using var stream = File.OpenRead(path);
            var frame = BitmapFrame.Create(stream, BitmapCreateOptions.DelayCreation, BitmapCacheOption.None);
            return $"Kích thước gốc: {frame.PixelWidth} × {frame.PixelHeight}";
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameBox.Text))
                ShowError("Hãy nhập tên background.");
            else if (_imagePath is null)
                ShowError("Hãy chọn ảnh background.");
            else
            {
                try
                {
                    _database.AddBackground(NameBox.Text, _imagePath);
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