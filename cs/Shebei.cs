using System;
using System.Collections.Generic;

using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace WinFroms窗体应用
{
    public class Shebei
    {
        [Browsable(true)]//是否显示true显示false不显示
        [Category("设备数据")]//分类
        [Description("设备的IP")]//解释
        public string IP { get; set; }
        [Browsable(true)]//是否显示true显示false不显示
        [Category("设备数据")]//分类
        [Description("设备端口")]//解释
        public string Port { get; set; }
        [Browsable(true)]//是否显示true显示false不显示
        [Category("日志")]//分类
        [Description("操作日志路径")]//解释
        public string Log { get; set; }
    }
}
