using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BatteryMonitoringUI//命名空间
{
    /// <summary>
    /// 窗口工具类
    /// </summary>
    public class FormTool
    {
        #region 窗体加载是发送

        [DllImport("user32.dll")]
        private static extern bool AnimateWindow(IntPtr intPtr, int dwTime, int dwFlags);
        private const Int32 DH = 0x00080000;//淡化
        private const Int32 AW_HOR_NEGATIVE = 0x00000002;//从右边到左边加载
        private const Int32 AW_HOR_POSITIVE = 0x00000001;//从左边到右边
        private const Int32 AW_VER_POSITIVE = 0x00000004;//从上到下
        private const Int32 AW_VER_NEGATIVE = 0x00000008;//从下到上

        #endregion

        #region 窗体无边框托管函数
        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();
        [DllImport("user32.dll")]
        private static extern bool SendMessage(IntPtr hwnd, int wMsg, int wParam, int IParam);
        private const int WM_SYSCOMMAND = 0x0112;
        private const int SC_MOVE = 0xF010;
        private const int HTCAPTIO = 0x0002;
        #endregion


        /// <summary>
        /// 无边框窗体拖动
        /// </summary>
        /// <param name="form">拖动窗体</param>
        public static void FormTool_BoundlessDrag(Form form)
        {
            ReleaseCapture();
            SendMessage(form.Handle, WM_SYSCOMMAND, SC_MOVE + HTCAPTIO, 0);
        }
        /// <summary>
        /// 窗体加载颜色
        /// </summary>
        /// <param name="form"></param>
        public static void FormTool_JZ(Form form)
        {
            AnimateWindow(form.Handle, 1000, AW_VER_POSITIVE);
        }

        /// <summary>
        /// 窗体关闭
        /// </summary>
        /// <param name="form">要关闭窗体</param>
        public static void FormTool_Close(Form form)
        {
            form.Close();
        }
        /// <summary>
        /// 窗体嵌套
        /// </summary>
        /// <param name="form"></param>
        /// <param name="panel_Container"></param>
        public static void FormTool_Nest(Form form, Panel panel_Container)
        {
       
            panel_Container.Controls.Clear();//关闭前面所以窗体
            form.TopLevel = false;//把他设置为非顶级
            form.FormBorderStyle = FormBorderStyle.None;//无边框
            form.Parent = panel_Container;//指定显示位置
            form.Dock = DockStyle.Fill;//跟这窗体变化而变化
            form.Show();
        }
        /// <summary>
        /// 加载嵌套窗体
        /// </summary>
        /// <param name="form">窗体</param>
        /// <param name="panel_Container">显示位置</param>
        public static void LoadNestedWindows(Form[] form, Panel panel_Container)
        {
            for (int i = 0; i < form.Length; i++)
            {
                form[i].TopLevel = false;//把他设置为非顶级
                form[i].FormBorderStyle = FormBorderStyle.None;//无边框
                form[i].Parent = panel_Container;//指定显示位置
                form[i].Dock = DockStyle.Fill;//跟这窗体变化而变化
                form[i].Show();
            }      
        }
        /// <summary>
        /// 窗体嵌套
        /// </summary>
        /// <param name="form"></param>
        /// <param name="panel_Container"></param>
        public static void FormTool_Nest(Form form, GroupBox panel_Container)
        {
            panel_Container.Controls.Clear();//关闭前面所以窗体
            form.FormBorderStyle = FormBorderStyle.None;//无边框
            form.TopLevel = false;//把他设置为非顶级
            form.Parent = panel_Container;//指定显示位置
            form.Dock = DockStyle.Fill;//跟这窗体变化而变化
            form.Show();
        }
        /// <summary>
        /// 窗体状态切换
        /// </summary>
        public static void FormStateHandoff(Form form) 
        {
            form.WindowState = form.WindowState == FormWindowState.Maximized ? FormWindowState.Normal : FormWindowState.Maximized;
        }
    }
}
