using System;
using System.Globalization;
using System.IO;
using System.Windows.Data;
using System.Windows.Media.Imaging;

namespace MiracleFootwearWpf.Windows
{
    internal class ImgConverter : IValueConverter
    {
        private static readonly BitmapImage Placeholder =
            new BitmapImage(new Uri("pack://application:,,,/Images/picture.png", UriKind.Absolute));

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string fileName = value as string;
            if (string.IsNullOrWhiteSpace(fileName))
                return Placeholder;

            string fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", fileName);
            if (!File.Exists(fullPath))
                return Placeholder;

            return new BitmapImage(new Uri(fullPath, UriKind.Absolute));
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }
}