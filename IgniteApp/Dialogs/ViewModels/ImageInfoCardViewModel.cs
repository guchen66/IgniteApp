using System;
using IgniteApp.Events;
using Stylet;

namespace IgniteApp.Dialogs.ViewModels
{
    public class ImageInfoCardViewModel : Screen, IHandle<ImageInfoTranEvent>
    {
        #region--属性--

        private string _fileName;
        public string FileName
        {
            get => _fileName;
            set => SetAndNotify(ref _fileName, value);
        }

        private string _filePath;
        public string FilePath
        {
            get => _filePath;
            set => SetAndNotify(ref _filePath, value);
        }

        private string _fileSize;
        public string FileSize
        {
            get => _fileSize;
            set => SetAndNotify(ref _fileSize, value);
        }

        private string _imageSize;
        public string ImageSize
        {
            get => _imageSize;
            set => SetAndNotify(ref _imageSize, value);
        }

        private string _pixelFormat;
        public string PixelFormat
        {
            get => _pixelFormat;
            set => SetAndNotify(ref _pixelFormat, value);
        }

        private DateTime? _createTime;
        public DateTime? CreateTime
        {
            get => _createTime;
            set => SetAndNotify(ref _createTime, value);
        }

        private DateTime? _updateTime;
        public DateTime? UpdateTime
        {
            get => _updateTime;
            set => SetAndNotify(ref _updateTime, value);
        }

        #endregion

        private readonly IEventAggregator _eventAggregator;

        public ImageInfoCardViewModel(IEventAggregator eventAggregator)
        {
            _eventAggregator = eventAggregator;
            _eventAggregator.Subscribe(this);
        }

        public void ExecuteBack()
        {
            RequestClose();
        }

        public void Handle(ImageInfoTranEvent message)
        {
            FileName = message.FileName;
            FilePath = message.FilePath;
            FileSize = message.FileSize;
            ImageSize = message.ImageSize;
            PixelFormat = message.PixelFormat;
            CreateTime = message.CreateTime;
            UpdateTime = message.UpdateTime;
        }
    }
}
