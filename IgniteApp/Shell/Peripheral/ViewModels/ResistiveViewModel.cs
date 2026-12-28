using IgniteApp.Bases;
using IT.Tangdao.Framework.Abstractions;using IT.Tangdao.Abstractions;
using IT.Tangdao.Abstractions.Loggers;
using IT.Tangdao.Abstractions.Messaging;
using IT.Tangdao.Framework.Abstractions.Navigation;
using IT.Tangdao.DaoTasks;
using IT.Tangdao.Framework.Extensions;using IT.Tangdao.Extensions;
using Stylet;
using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace IgniteApp.Shell.Peripheral.ViewModels
{
    public class ResistiveViewModel : Screen,ITangdaoPage
    {
        private static readonly ITangdaoLogger Logger = TangdaoLogger.Get(typeof(ResistiveViewModel));

        public ResistiveViewModel() 
        {
            // 初始化代码
        }

        private TextBox _content;

        public TextBox Content
        {
            get => _content;
            set => SetAndNotify(ref _content, value);
        }

        private string _data;

        public string Data
        {
            get => _data;
            set => SetAndNotify(ref _data, value);
        }

        public string PageTitle =>DisplayName;

        public void BreakUI()
        {
            // 完整的性能测试
            TangdaoTaskScheduler.Execute(dao: daoTask =>
            {
                Content = new TextBox();
                Content.Text = "qqq";

                Thread.Sleep(1000);
                Data = daoTask.Duration();
            });
        }

        public void GetData()
        {
            Task.Run(() =>
            {
                string cache = "Hello";
                Data = cache;
            });
        }

        public void OnNavigatedTo(ITangdaoParameter parameter = null)
        {
            
        }

        public void OnNavigatedFrom()
        {
            
        }

        public bool CanNavigateAway()
        {
            return true;
        }
    }
}