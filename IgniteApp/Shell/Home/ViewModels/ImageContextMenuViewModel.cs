using HandyControl.Controls;
using IgniteApp.Bases;
using IgniteApp.Dialogs.ViewModels;
using IgniteApp.Events;
using IgniteShared.Globals.Local;
using IT.Tangdao.Framework.Commands;using IT.Tangdao.Commands;
using IT.Tangdao.Enums;
using IT.Tangdao.Framework.Extensions;using IT.Tangdao.Extensions;
using IT.Tangdao.Framework.Infrastructure;using IT.Tangdao.Infrastructure;
using IT.Tangdao.Paths;
using Microsoft.Win32;
using Stylet;
using StyletIoC;
using System;
using System.Drawing;
using System.IO;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace IgniteApp.Shell.Home.ViewModels
{
    public class ImageContextMenuViewModel : ViewModelBase
    {
        public ImageContextMenuViewModel(IWindowManager windowManager, IEventAggregator eventAggregator)
        {
            _windowManager = windowManager;
            _eventAggregator = eventAggregator;
            SaveImageCommand = new TangdaoCommand<ImageSource>(ExecuteSaveImage);
            GetImageInfoCommand = new TangdaoCommand<ImageSource>(ExecuteGetImageInfo);
        }

        private void ExecuteGetImageInfo(ImageSource imageSource)
        {
            if (imageSource == null) return;

            try
            {
                // ---- 步骤 1：拿文件路径（如果是从文件加载的） ----
                string filePath = ResolveFilePath(imageSource);

                // ---- 步骤 2：拿图像尺寸和像素格式 ----
                // BitmapImage / BitmapFrame / ... 都继承自 BitmapSource
                var bitmapSource = imageSource as BitmapSource;
                int pixelWidth = bitmapSource?.PixelWidth ?? 0;
                int pixelHeight = bitmapSource?.PixelHeight ?? 0;
                // PixelFormat 是 struct，先判 bitmapSource 再 ToString
                string pixelFormat = bitmapSource != null ? bitmapSource.Format.ToString() : "Unknown";

                // ---- 步骤 3：拿文件系统信息（有路径才查得到） ----
                long fileSize = 0;
                // 取不到文件时保持 null，信息卡显示占位符，不再用 DateTime.MinValue 冒充
                DateTime? creationTime = null;
                DateTime? lastWriteTime = null;

                if (!string.IsNullOrEmpty(filePath))
                {
                    var filePathInfo = TangdaoPath.AsPath(filePath).Build();
                    var filePathProbe = filePathInfo.Probe();
                    if (filePathProbe.IsSuccess && filePathProbe.Data == PathKind.File)
                    {
                        var fileInfo = new FileInfo(filePathInfo.Value);
                        fileSize = fileInfo.Length;
                        creationTime = fileInfo.CreationTime;
                        lastWriteTime = fileInfo.LastWriteTime;
                    }
                }

                // ---- 步骤 4：组装事件 ----
                var imageInfoTranEvent = new ImageInfoTranEvent()
                {
                    FilePath = filePath,
                    FileName = string.IsNullOrEmpty(filePath) ? "Memory Image" : Path.GetFileName(filePath),
                    FileSize = FormatFileSize(fileSize),
                    ImageSize = $"{pixelWidth} × {pixelHeight}",
                    PixelFormat = pixelFormat,
                    CreateTime = creationTime,
                    UpdateTime = lastWriteTime,
                };

                // ---- 步骤 5：显示信息卡 ----
                _windowManager.ShowWindow(ImageInfoCardViewModel);
                _eventAggregator.Publish(imageInfoTranEvent);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"获取图片信息失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 从 ImageSource 中解析文件路径
        /// 覆盖场景：绝对 file:// URI、相对路径 BitmapImage、Decoder 来源
        /// </summary>
        private static string ResolveFilePath(ImageSource imageSource)
        {
            if (imageSource is BitmapImage bitmapImage && bitmapImage.UriSource != null)
            {
                var uri = bitmapImage.UriSource;

                // 场景 A：绝对 file:// URI → 直接取 LocalPath
                if (uri.IsAbsoluteUri && uri.IsFile)
                {
                    return uri.LocalPath;
                }

                // 场景 B：相对 URI（StringToImageSourceConverter 用 UriKind.Relative 加载的）
                // 相对路径不能再交给 Path.GetFullPath（它依赖进程当前工作目录），
                // 统一以程序运行目录（MainBin，即 GetDomainBaseDirectory）为基准拼绝对路径
                if (!uri.IsAbsoluteUri && !string.IsNullOrEmpty(uri.OriginalString))
                {
                    var candidate = BuildAbsolutePath(uri.OriginalString);
                    var candidateProbe = TangdaoPath.AsPath(candidate).Build().Probe();
                    if (candidateProbe.IsSuccess && candidateProbe.Data == PathKind.File)
                    {
                        return candidate;
                    }
                }
            }

            // 场景 C：只有 BitmapFrame（解码帧）才带 Decoder，
            // BitmapImage 已由上面的 UriSource 分支处理，此处不再对任意 BitmapSource 做 Create
            if (imageSource is BitmapFrame frame)
            {
                try
                {
                    if (frame.Decoder != null && frame.Decoder.Frames.Count > 0)
                    {
                        var candidate = frame.Decoder.Frames[0].ToString();
                        if (Uri.TryCreate(candidate, UriKind.Absolute, out var uri) && uri.IsFile)
                        {
                            return uri.LocalPath;
                        }
                    }
                }
                catch
                {
                    // BitmapFrame.Create 可能抛异常，静默回退
                }
            }

            return string.Empty;
        }

        /// <summary>
        /// 把图片路径规整为绝对路径。
        /// 已是绝对路径直接返回；相对路径一律以程序运行目录（MainBin）为基准拼接，
        /// 避免 Path.GetFullPath 依赖进程当前工作目录导致指向错误的文件。
        /// </summary>
        private static string BuildAbsolutePath(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                return string.Empty;
            }

            string normalized = path.Replace('/', Path.DirectorySeparatorChar);
            if (Path.IsPathRooted(normalized))
            {
                return Path.GetFullPath(normalized);
            }

            return TangdaoPath
                .AsPath(FileQueryable.GetDomainBaseDirectory())
                .Combine(normalized)
                .Build()
                .Value;
        }

        /// <summary>
        /// 将字节数格式化为 KB/MB/GB 可读字符串
        /// </summary>
        private static string FormatFileSize(long bytes)
        {
            string[] units = { "B", "KB", "MB", "GB" };
            double size = bytes;
            int unitIndex = 0;
            while (size >= 1024 && unitIndex < units.Length - 1)
            {
                size /= 1024;
                unitIndex++;
            }
            return $"{size:0.##} {units[unitIndex]}";
        }

        private void ExecuteSaveImage(ImageSource imageSource)
        {
            // 确保ImageSource是BitmapSource类型
            if (imageSource is BitmapSource bitmapSource)
            {
                var openFilePath = IgniteInfoLocation.Images;
                // 检查路径是否存在，如果不存在则使用默认路径
                if (!Directory.Exists(openFilePath))
                {
                    openFilePath = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures);
                }
                // 创建SaveFileDialog
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "JPEG Image|*.jpg|PNG Image|*.png|Bitmap Image|*.bmp";
                saveFileDialog.Title = "保存图片";

                saveFileDialog.InitialDirectory = openFilePath;
                string currentTime = DateTime.Now.ToString("yyyy-MM-dd-HH-mm-ss");
                saveFileDialog.FileName = currentTime;
                // 显示保存文件对话框
                if (saveFileDialog.ShowDialog() == true)
                {
                    // 获取文件完整路径
                    string filename = saveFileDialog.FileName;

                    StringComparer comparer = StringComparer.OrdinalIgnoreCase;
                    // 根据文件扩展名选择编码器
                    BitmapEncoder encoder;
                    if (Path.GetExtension(filename).EqualsIgnoreCase(".jpg"))
                    {
                        encoder = new JpegBitmapEncoder();
                    }
                    else if (Path.GetExtension(filename).EqualsIgnoreCase(".png"))
                    {
                        encoder = new PngBitmapEncoder();
                    }
                    else
                    {
                        encoder = new BmpBitmapEncoder();
                    }

                    // 将BitmapSource添加到帧中并保存
                    encoder.Frames.Add(BitmapFrame.Create(bitmapSource));
                    using (var fileStream = new FileStream(filename, FileMode.Create))
                    {
                        encoder.Save(fileStream);
                        MessageBox.Success("保存成功");
                    }
                }
                else
                {
                    MessageBox.Success("保存图片已取消");
                }
            }
            else
            {
                MessageBox.Show("不支持的图像源类型。");
            }
        }

        public void CreateGrayImage(string filePath)
        {
            //加载图像
            var curBitmap = (Bitmap)Image.FromFile(filePath);
            Rectangle rect = new Rectangle(0, 0, curBitmap.Width, curBitmap.Height);
            System.Drawing.Imaging.BitmapData bmpData = curBitmap.LockBits(rect, System.Drawing.Imaging.ImageLockMode.ReadWrite, curBitmap.PixelFormat);
            IntPtr ptr = bmpData.Scan0;
            int bytes = curBitmap.Width * curBitmap.Height * 3;
            byte[] rgbValues = new byte[bytes];
            System.Runtime.InteropServices.Marshal.Copy(ptr, rgbValues, 0, bytes);
            double colorTemp = 0;
            for (int i = 0; i < rgbValues.Length; i += 3)
            {
                colorTemp = rgbValues[i + 2] * 0.299 + rgbValues[i + 1] * 0.587 + rgbValues[i] * 0.114;
                rgbValues[i] = rgbValues[i + 1] = rgbValues[i + 2] = (byte)colorTemp;
            }
            System.Runtime.InteropServices.Marshal.Copy(rgbValues, 0, ptr, bytes);
            curBitmap.UnlockBits(bmpData);
        }

        public ICommand SaveImageCommand { get; set; }
        public ICommand GetImageInfoCommand { get; set; }
        public IEventAggregator _eventAggregator { get; set; }
        public IWindowManager _windowManager { get; set; }

        [Inject]
        public ImageInfoCardViewModel ImageInfoCardViewModel { get; set; }
    }
}