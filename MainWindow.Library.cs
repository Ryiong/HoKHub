using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using HoKHub.Models;
using HoKHub.Services;
using HoKHub.Views;
using Microsoft.Data.Sqlite;

namespace HoKHub
{
    public record CardItem(long Id, string Name, ImageSource? Image, string File = "", string Splash = "");

    public partial class MainWindow
    {
        private readonly Dictionary<string, ImageSource> _thumbnails = new();
        private HeroRole _roleFilter = HeroRole.None;
        private bool _libraryReady;

        private void InitLibrary()
        {
            _libraryReady = true;
            LoadHeroes();
            LoadBackgrounds();
        }

        private void LoadHeroes()
        {
            HeroDisplay.ItemsSource = _database.GetHeroes(_roleFilter)
                .Select(h => new CardItem(h.Id, h.Name, Thumbnail(h.ImageFile, 128), h.ImageFile, h.SplashFile))
                .ToList();
        }

        private void LoadBackgrounds()
        {
            BackgroundDisplay.ItemsSource = _database.GetBackgrounds()
                .Select(b => new CardItem(b.Id, b.Name, Thumbnail(b.ImageFile, 256), b.ImageFile))
                .ToList();
        }

        private ImageSource? Thumbnail(string file, int width)
        {
            if (_thumbnails.TryGetValue(file, out var cached))
                return cached;
            try
            {
                var image = ImageLoader.Load(_database.GetImagePath(file), width);
                _thumbnails[file] = image;
                return image;
            }
            catch (Exception ex) when (ex is IOException or NotSupportedException or UnauthorizedAccessException)
            {
                return null;
            }
        }

        private void RoleTab_Checked(object sender, RoutedEventArgs e)
        {
            _roleFilter = Enum.Parse<HeroRole>((string)((RadioButton)sender).Tag);
            if (_libraryReady)
                LoadHeroes();
        }

        private void DeleteHero_Click(object sender, RoutedEventArgs e)
        {
            if (((FrameworkElement)sender).DataContext is CardItem item &&
        TryDelete(item.Name, () => _database.DeleteHero(item.Id)))
                LoadHeroes();
        }

        private void DeleteBackground_Click(object sender, RoutedEventArgs e)
        {
            if (((FrameworkElement)sender).DataContext is CardItem item &&
        TryDelete(item.Name, () => _database.DeleteBackground(item.Id)))
                LoadBackgrounds();
        }

        private bool TryDelete(string name, Action delete)
        {
            if (!ConfirmWindow.Ask(this, "Xóa?", $"Bạn có chắc muốn xóa \"{name}\"?"))
                return false;
            try
            {
                delete();
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or SqliteException)
            {
                MessageBox.Show(this, ex.Message, "Không xóa được");
            }
            return true;
        }
    }
}