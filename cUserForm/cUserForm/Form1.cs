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
using System.Runtime.InteropServices;
using System.IO;
using System.Diagnostics;
using WeifenLuo.WinFormsUI.Docking;
using 视觉库_采集图片;

namespace cUserForm
{
    public partial class Form1 : UIPage
    {
        
        bool Loaded = false;
        public publicClass publicClass = new publicClass();
        

        public Form1()
        {
            InitializeComponent();
            LogAuto.Init(new List<UIRichTextBox>()
            {
                uiRichTextBox2
            });

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            if (!Loaded)
            {
                Loaded = true;
                cUserForm.setting = cUserForm.setting.Load();
                OpenNewProduct();
                cMainModel.cMainModel.eventOpenProduct += OpenNewProduct;
                TurbowarpFlow turbowarpFlow = new TurbowarpFlow();
                turbowarpFlow.Init("上位机");
               
            }
        }
        /// <summary>
        /// 切换产品时更新参数
        /// </summary>
        /// <returns></returns>
        bool OpenNewProduct()
        {
            tbx_VisionNum.IntValue = cUserForm.setting.iVisionNum;
            tbx_FlowBuildPath.Text = cUserForm.setting.FlowBuildPath;
            publicClass.ShowHalconView(uiTableLayoutPanel1);
            return true;
        }

        private void tbx_VisionNum_TextChanged(object sender, EventArgs e)
        {
            cUserForm.setting.iVisionNum = tbx_VisionNum.IntValue;
            publicClass.ShowHalconView(uiTableLayoutPanel1);
        }
        
        private void uiTextBox1_TextChanged(object sender, EventArgs e)
        {
            cUserForm.setting.FlowBuildPath = tbx_FlowBuildPath.Text;
        }

        /// <summary>
        /// 选择前端exe的路径
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void tbx_FlowBuildPath_ButtonClick(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog openFileDialog = new OpenFileDialog();
                openFileDialog.ShowDialog();
                cUserForm.setting.FlowBuildPath = openFileDialog.FileName;
                tbx_FlowBuildPath.Text = cUserForm.setting.FlowBuildPath;
            }
            catch (Exception)
            {

                throw;
            }
        }

        /// <summary>
        /// 前端软件嵌入与分离
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void uiTabControl1_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (uiTabControl1.SelectedIndex == 3)
            {
                if (!publicClass.ShowPanle)
                {
                    tabPage3.Text = "流程拖拉拽(双击拖出)";
                    publicClass.ShowEXEToPanle(panel1);
                    publicClass.ShowPanle = true;
                }
                else
                {
                    tabPage3.Text = "流程拖拉拽(双击缩回)";
                    publicClass.UnembedProcess(publicClass.m_AppProcess);
                    publicClass.ShowPanle = false;
                }
                
            }
            
        }

        /// <summary>
        /// 前端软件嵌入时自适应大小
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void panel1_Resize(object sender, EventArgs e)
        {
            publicClass.MoveWindow(panel1);
        }

        private void uiButton1_Click(object sender, EventArgs e)
        {
            try
            {
                foreach (string item in cMainModel.cMainModel.MainVision.DicListVisionTask.Keys)
                {
                    视觉库_采集图片.视觉库_采集图片 temp = (视觉库_采集图片.视觉库_采集图片)cMainModel.cMainModel.MainVision.DicListVisionTask[item].Find(s => s.ToolType == "采集图片");
                    temp.setting.ImageFrom = "模板图片";

                }
                ShowSuccessTip("所有视觉任务均设置为模板图片模式！");
            }
            catch (Exception)
            {

               
            }
        }

        private void uiButton2_Click(object sender, EventArgs e)
        {
            try
            {
                foreach (string item in cMainModel.cMainModel.MainVision.DicListVisionTask.Keys)
                {
                    视觉库_采集图片.视觉库_采集图片 temp = (视觉库_采集图片.视觉库_采集图片)cMainModel.cMainModel.MainVision.DicListVisionTask[item].Find(s => s.ToolType == "采集图片");
                    temp.setting.ImageFrom = "相机采图";

                }
                ShowSuccessTip("所有视觉任务均设置为相机采图模式！");
            }
            catch (Exception)
            {


            }
        }
    }





}
