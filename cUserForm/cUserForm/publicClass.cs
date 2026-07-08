using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using HalconDotNet;
using System.Threading;
using cMainModel;
using System.IO;
using System.Runtime.InteropServices.ComTypes;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Collections;
using ViewControl;
using System.Net.Sockets;
using Sunny.UI;
using System.Reflection;
using static System.Net.WebRequestMethods;
using Microsoft.SqlServer.Server;
using static cMainModel.Vision;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Numerics;
using MathNet.Numerics;
using Motion;
using System.Collections.Concurrent;
using 通讯库_Modbus;
using System.Runtime.InteropServices;
using System.IO;
using System.Diagnostics;

namespace cUserForm
{
    public class publicClass
    {
        //将子窗体嵌入到父窗体，可用于在窗体中嵌入Exe文件
        [DllImport("user32.dll", SetLastError = true)]
        static extern long SetParent(IntPtr hWndChild, IntPtr hWndNewParent);
        //32位系统使用,作用去除边框
        [DllImport("user32.dll", EntryPoint = "SetWindowLong", CharSet = CharSet.Auto)]
        static extern IntPtr SetWindowLongPtr32(HandleRef hWnd, int nIndex, int dwNewLong);
        //64位系统使用，作用去除边框
        [DllImport("user32.dll", EntryPoint = "SetWindowLongPtr", CharSet = CharSet.Auto)]
        static extern IntPtr SetWindowLongPtr64(HandleRef hWnd, int nIndex, int dwNewLong);
        //移动窗体
        [DllImport("user32.dll", SetLastError = true)]
        static extern bool MoveWindow(IntPtr hwnd, int x, int y, int cx, int cy, bool repaint);


        //设置嵌入exe的常量
        private const int nIndex = -16;
        private const int dwNewLong = 0x10000000;
        Process m_AppProcess;



        /// <summary>
        /// 将指定路径的Exe文件嵌入到指定的窗口容器中
        /// </summary>
        /// <param name="processPath">进程路径</param>
        /// <param name="sleepTime">等待启动时间,单位ms</param>
        /// <param name="parentControl">父容器</param>
        /// <returns></returns>
        bool EmbedProcess(System.Windows.Forms.Control parentControl)
        {
            //等待应用启动
            //   EmbedProcess(path, 1000, panel1);
            // System.Threading.Thread.Sleep(sleepTime);
            //  Environment.Is64BitOperatingSystem
            //获取该进程的句柄
            try
            {
                SetParent(m_AppProcess.MainWindowHandle, parentControl.Handle);
                //去除边框
                //判断系统位数
                if (IntPtr.Size == 4)
                {
                    //32位系统
                    SetWindowLongPtr32(new HandleRef(this, m_AppProcess.MainWindowHandle), nIndex, dwNewLong);
                }
                else
                {
                    //64位系统
                    SetWindowLongPtr64(new HandleRef(this, m_AppProcess.MainWindowHandle), nIndex, dwNewLong);
                }
                //移动窗体
                MoveWindow(m_AppProcess.MainWindowHandle, 0, 0, parentControl.Width, parentControl.Height, true);
            }
            catch (Exception)
            {
                return false;
            }
            return true;
        }

        public void startEXE(Panel panel1)
        {
            int num = panel1.Controls.Count;
            ProcessStartInfo info = new ProcessStartInfo();
            info.FileName = cUserForm.setting.FlowBuildPath;
            info.UseShellExecute = false;
            info.CreateNoWindow = false;
            info.WindowStyle = ProcessWindowStyle.Minimized;
            m_AppProcess = Process.Start(info);
            if (m_AppProcess.WaitForInputIdle(-1))
            {
                System.Threading.Thread.Sleep(500);
                if (EmbedProcess(panel1))
                {
                    return;
                }
            }
            MessageBox.Show("启动失败！");
        }



        /// <summary>
        /// 根据视觉窗口数量排布主界面窗口
        /// </summary>
        /// <param name="CCDName"></param>
        public void ShowHalconView(UITableLayoutPanel uiTableLayoutPanel1,  string CCDName = "")
        {
            try
            {
                cUserForm.setting.hWindowControls = new HalconView[cUserForm.setting.iVisionNum];
                for (int i = 0; i < cUserForm.setting.hWindowControls.Length; i++)
                {
                    cUserForm.setting.hWindowControls[i] = new HalconView();
                    cUserForm.setting.hWindowControls[i].Dock = DockStyle.Fill;
                    cUserForm.setting.hWindowControls[i].ViewName = $"窗口{i + 1}";
                    //cUserForm.setting.hWindowControls[i].UserControlLabDClicked += HalconView_UserControlLabDClicked;
                    //cUserForm.setting.hWindowControls[i].ContextMenuStrip = uiContextMenuStrip1;//再图像上右键快速进入视觉工具
                }

                uiTableLayoutPanel1.Controls.Clear();
                if (CCDName != "")
                {
                    uiTableLayoutPanel1.RowCount = 1;
                    uiTableLayoutPanel1.ColumnCount = 1;
                    uiTableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
                    uiTableLayoutPanel1.ColumnStyles.Add(new RowStyle(SizeType.Percent, 50));

                    int num = 0;
                    foreach (HalconView item in cUserForm.setting.hWindowControls)
                    {
                        if (item.ViewName == CCDName)
                        {
                            break;
                        }
                        num++;
                    }
                    uiTableLayoutPanel1.Controls.Add(cUserForm.setting.hWindowControls[num]);
                }
                else
                {
                    int Rows = 0;
                    int Columns = 0;
                    AutoRowColumn(cUserForm.setting.iVisionNum, ref Rows, ref Columns);

                    uiTableLayoutPanel1.RowCount = Rows;
                    uiTableLayoutPanel1.ColumnCount = Columns;
                    for (int i = 0; i < Rows; i++)
                    {
                        uiTableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
                    }
                    for (int i = 0; i < Columns; i++)
                    {
                        uiTableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
                    }

                    foreach (HalconView item in cUserForm.setting.hWindowControls)
                    {
                        uiTableLayoutPanel1.Controls.Add(item);
                    }
                }
            }
            catch (Exception)
            {

            }
        }


        /// <summary>
        /// 相机数量自动分行列
        /// </summary>
        /// <param name="Num">相机数量</param>
        /// <param name="Rows">返回几行</param>
        /// <param name="Columns">返回几列</param>
        void AutoRowColumn(int Num, ref int Rows, ref int Columns)
        {
            if (Rows * Columns >= Num)//行列数能满足，则返回行列数值
            {
                //跳出
            }
            else
            {
                if (Columns > Rows)
                {
                    Rows++;
                    AutoRowColumn(Num, ref Rows, ref Columns);
                }
                else
                {
                    Columns++;
                    AutoRowColumn(Num, ref Rows, ref Columns);
                }
            }
        }



        /// <summary>
        /// 删除自动生产Log日志
        /// </summary>
        /// <param name="folderPath">文件路径</param>
        /// <param name="saveDays">保留天数</param>
        public void DeleteAutomaticallyLog(string folderPath, int saveDays)
        {
            // 确保路径存在  
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }
            // 转换保存天数为TimeSpan，以便用于日期比较
            TimeSpan saveTimeSpan = TimeSpan.FromDays(saveDays);
            DateTime cutoffDate = DateTime.Now.Subtract(saveTimeSpan);

            // 获取文件夹路径下的所有子目录  
            var directoriesZ = Directory.GetDirectories(folderPath);
            // 解析目录名称中的日期，并筛选出有效的日期  
            var validDirectories = directoriesZ
                .Select(dir => new
                {
                    Path = dir,//路径
                    Name = Path.GetFileName(dir),//名称
                    Date = ParseDateFromDirectoryName(dir)//日期
                })
                .Where(dir => dir.Date.HasValue)
                .ToList();

            // 根据日期排序目录，并保留最新的 saveDays 个目录  
            var sortedDirectories = validDirectories
                .OrderByDescending(dir => dir.Date.Value)
                .ToList();

            // 删除早于保留日期的目录  
            foreach (var dir in sortedDirectories.Skip(saveDays))
            {
                try
                {
                    Directory.Delete(dir.Path, true); // 删除目录及其所有内容  
                    LogAuto.Notify($"已经删除过期LOG：{dir.Path}！！！", LogName.删除LOG记录);

                }
                catch (Exception ex)
                {
                    MessageBox.Show("删除目录错误: " + dir.Path + ". Exception: " + ex.Message);
                }
            }
        }


        // 辅助方法：从目录名称中解析日期  
        private static DateTime? ParseDateFromDirectoryName(string directoryPath)
        {
            string directoryName = Path.GetFileName(directoryPath);
            DateTime parsedDate;
            if (DateTime.TryParseExact(directoryName, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out parsedDate))
            {
                return parsedDate;
            }
            return null;
        }

    }
}
