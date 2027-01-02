using IT.Tangdao.Framework.Markup;
using System.Linq;

namespace IgniteApp.Assets.Themes
{
    /// <summary>
    /// 全局Combobox数据共享
    /// </summary>
    public class ComboboxOptions
    {
        public static void SetTheme()
        {
            //精度
            OptionItemsSourceExtension.OptionsPool["Accuracy"] = new[] { "X1", "Y1", "X2", "Y2", };

            //端口
            OptionItemsSourceExtension.OptionsPool["COMS"] =Enumerable.Range(1, 20).Select(i => $"COM{i}").ToArray();

            //数据位
            OptionItemsSourceExtension.OptionsPool["DataBits"] = new[] { "5", "6", "7", "8" };

            //停止位
            OptionItemsSourceExtension.OptionsPool["StopBits"] = new[] { "1", "1.5", "2"};

            //校验位
            OptionItemsSourceExtension.OptionsPool["Parity"] = new[] { "None", "Odd", "Even", "Mark", "Space" };

            //波特率
            OptionItemsSourceExtension.OptionsPool["BaudRates"] = new[] { "9600", "14400", "19200", "38400", "115200" };
        }
    }
}