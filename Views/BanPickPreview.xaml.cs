using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using HoKHub.Models;

namespace HoKHub.Views
{
    public partial class BanPickPreview : UserControl
    {
        public BanPickPreview()
        {
            InitializeComponent();
            DataContext = new BanPickState();
        }

        public BanPickState State => (BanPickState)DataContext;

        public void ExportPng(string path)
        {
            State.IsExporting = true;
            try
            {
                UpdateLayout();
                Dispatcher.Invoke(() => { }, DispatcherPriority.Render);

                int width = (int)Width, height = (int)Height;
                var visual = new DrawingVisual();
                using (var context = visual.RenderOpen())
                    context.DrawRectangle(new VisualBrush(this), null, new Rect(0, 0, width, height));

                var bitmap = new RenderTargetBitmap(width, height, 96, 96, PixelFormats.Pbgra32);
                bitmap.Render(visual);
                bitmap.Freeze();

                var encoder = new PngBitmapEncoder();
                encoder.Frames.Add(BitmapFrame.Create(bitmap));
                using var stream = File.Create(path);
                encoder.Save(stream);
            }
            finally
            {
                State.IsExporting = false;
            }
        }

        private void Slot_Click(object sender, MouseButtonEventArgs e)
        {
            if (((FrameworkElement)sender).DataContext is Slot slot)
                State.Select(slot.IsActive ? null : slot);
        }

        private void Slot_Clear(object sender, MouseButtonEventArgs e)
        {
            if (((FrameworkElement)sender).DataContext is Slot slot)
                slot.Clear();
            e.Handled = true;
        }
    }
}