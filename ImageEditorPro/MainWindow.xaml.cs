using Microsoft.Win32;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace ImageEditorPro
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        BitmapImage originalImage;

        public void LoadPhoto(object sender, RoutedEventArgs e)
        {
            var open = new OpenFileDialog();
            open.Filter = "Images|*.png;*.jpg;*.jpeg;*.bmp";

            if (open.ShowDialog() == true)
            {
                originalImage = new BitmapImage(new Uri(open.FileName));
                Preview.Source = originalImage;
            }
        }

        public void SaveImage(object sender, RoutedEventArgs e)
        {
            if (originalImage == null) return;

            var dialog = new SaveFileDialog();
            dialog.Filter = "PNG Image|*.png";

            if (dialog.ShowDialog() == true)
            {
                using (var file = File.OpenWrite(dialog.FileName))
                {
                    var encoder = new PngBitmapEncoder();
                    encoder.Frames.Add(BitmapFrame.Create(originalImage));
                    encoder.Save(file);
                }
            }
        }

        private void Slider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (originalImage == null) return;

            var editableBitmap = new WriteableBitmap(originalImage);
            double intensity = e.NewValue / 100.0;

            ApplySepia(editableBitmap, intensity);
            Preview.Source = editableBitmap;
        }

        private void ApplySepia(WriteableBitmap wbm, double intensity)
        {
            wbm.Lock();

            int width = wbm.PixelWidth;
            int height = wbm.PixelHeight;
            int stride = wbm.BackBufferStride;
            IntPtr buffer = wbm.BackBuffer;

            unsafe
            {
                byte* pBuffer = (byte*)buffer.ToPointer();

                for (int y = 0; y < height; y++)
                {
                    for (int x = 0; x < width; x++)
                    {
                        byte* pixelPtr = pBuffer + (y * stride) + (x * 4);

                        byte blue = pixelPtr[0];
                        byte green = pixelPtr[1];
                        byte red = pixelPtr[2];

                        int tr = (int)(0.393 * red + 0.769 * green + 0.189 * blue);
                        int tg = (int)(0.349 * red + 0.686 * green + 0.168 * blue);
                        int tb = (int)(0.272 * red + 0.534 * green + 0.131 * blue);

                        pixelPtr[0] = (byte)(blue + (Math.Min(255, tb) - blue) * intensity);
                        pixelPtr[1] = (byte)(green + (Math.Min(255, tg) - green) * intensity);
                        pixelPtr[2] = (byte)(red + (Math.Min(255, tr) - red) * intensity);
                    }
                }
            }

            wbm.AddDirtyRect(new Int32Rect(0, 0, width, height));
            wbm.Unlock();
        }
    }
}