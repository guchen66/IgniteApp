using System;

namespace IgniteApp.Events
{
    public class ImageInfoTranEvent
    {
        public string FileName { get; set; }
        public string FilePath { get; set; }
        public string FileSize { get; set; }
        public string ImageSize { get; set; }
        public string PixelFormat { get; set; }
        public DateTime? CreateTime { get; set; }
        public DateTime? UpdateTime { get; set; }
    }
}