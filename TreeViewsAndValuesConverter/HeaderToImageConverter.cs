using TreeViewsAndValuesConverter.Directory.Data;
using System.Windows.Media.Imaging;
using System.Globalization;
using System.Windows.Data;

namespace TreeViewsAndValuesConverter
{
    [ValueConversion(typeof(DirectoryItemType), typeof(BitmapImage))]
    public class HeaderToImageConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            // by default we will use the file icon
            var image = "Images/file.png";

            switch ((DirectoryItemType)value)
            {
                case DirectoryItemType.Drive:
                    image = "Images/drive.png";
                    break;
                case DirectoryItemType.Folder:
                    image = "Images/folder-closed.png";
                    break;
            }


            // site-of-origin (files copied to output)
            return new BitmapImage(new Uri($"pack://siteoforigin:,,,/{image}"));

            // or relative to app working dir
            return new BitmapImage(new Uri($"Images/drive.png", UriKind.RelativeOrAbsolute));
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
 