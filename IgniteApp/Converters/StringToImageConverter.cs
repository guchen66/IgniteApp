using IT.Tangdao.Enums;
using IT.Tangdao.Framework.Infrastructure;using IT.Tangdao.Infrastructure;
using IT.Tangdao.Paths;
using System;
using System.Drawing;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace IgniteApp.Converters
{
    public class StringToImageSourceConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string path = value as string;
            if (string.IsNullOrWhiteSpace(path))
            {
                return null;
            }

            try
            {
                // 绝对 URI（file:// 或 pack://）直接使用，file 场景下后续可精确取到文件属性
                Uri absoluteUri;
                if (Uri.TryCreate(path, UriKind.Absolute, out absoluteUri))
                {
                    return new BitmapImage(absoluteUri) { CacheOption = BitmapCacheOption.OnLoad };
                }

                // pack 相对路径（/Assembly;component/...）保持原有相对加载行为
                if (path.TrimStart().StartsWith("/") ||
                    path.IndexOf(";component", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return new BitmapImage(new Uri(path, UriKind.Relative)) { CacheOption = BitmapCacheOption.OnLoad };
                }

                // 其余相对路径以程序运行目录（MainBin）为基准拼成绝对路径
                var imagePath = TangdaoPath
                    .AsPath(FileQueryable.GetDomainBaseDirectory())
                    .Combine(path.Replace('/', '\\'))
                    .Build();

                var probe = imagePath.Probe();
                if (probe.IsSuccess && probe.Data == PathKind.File)
                {
                    return new BitmapImage(new Uri(imagePath.Value, UriKind.Absolute)) { CacheOption = BitmapCacheOption.OnLoad };
                }

                // 兜底：随程序发布的默认图 MainBin\Assets\Images\404.png
                var fallback = TangdaoPath
                    .AsPath(FileQueryable.GetDomainBaseDirectory())
                    .Combine(@"Assets\Images")
                    .Combine("404.png")
                    .Build();

                var fallbackProbe = fallback.Probe();
                if (fallbackProbe.IsSuccess && fallbackProbe.Data == PathKind.File)
                {
                    return new BitmapImage(new Uri(fallback.Value, UriKind.Absolute)) { CacheOption = BitmapCacheOption.OnLoad };
                }

                return null;
            }
            catch
            {
                // 图片不存在/损坏时不影响界面渲染
                return null;
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return null;
        }
    }

    public static class ImageConverter2
    {
        [DllImport("gdi32.dll")]
        public static extern bool DeleteObject(IntPtr intPtr);

        public static ImageSource BitmapToImageSourceConvert(Bitmap bitmap)
        {
            IntPtr intPtr = bitmap.GetHbitmap();
            ImageSource imageSource = System.Windows.Interop.Imaging.CreateBitmapSourceFromHBitmap(intPtr, IntPtr.Zero, System.Windows.Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());

            //释放内存
            if (!DeleteObject(intPtr))
            {
                throw new System.ComponentModel.Win32Exception();
            }

            return imageSource;
        }
    }
}
