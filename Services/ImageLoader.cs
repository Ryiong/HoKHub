using System;
using System.IO;
using System.Windows.Media.Imaging;

namespace HoKHub.Services
{
    public static class ImageLoader
    {
        public static BitmapImage Load(string path, int decodeWidth)
        {
            using var stream = File.OpenRead(path);
            var image = new BitmapImage();
            image.BeginInit();
            image.CacheOption = BitmapCacheOption.OnLoad;
            image.DecodePixelWidth = decodeWidth;
            image.StreamSource = stream;
            image.EndInit();
            image.Freeze();
            return image;
        }
    }
}