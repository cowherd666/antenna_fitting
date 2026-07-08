using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Sunny.UI;
using ViewControl;
using cMainModel;
using HalconDotNet;
using System.IO;
using System.Threading;

namespace 视觉库_形状匹配
{
    public partial class 窗口 : UIForm
    {
        视觉库_形状匹配 MatchModel;



        public 窗口()
        {
            InitializeComponent();
        }
        public 窗口(视觉库_形状匹配 temp)
        {
            MatchModel = temp;
            InitializeComponent();
        }
        bool Loading = false;
        private void 窗口_Load(object sender, EventArgs e)
        {
            this.Text = "视觉任务:" + MatchModel.VisionTaskName + " 工具类型：" + MatchModel.ToolType;
            Loading = true;
            uiTextBox1_EnV.Text = MatchModel.ToolName;
            uiCheckBox1_EnV.Checked = MatchModel.Enable;


            if (MatchModel.setting.ImageFrom == null)
            {
                MatchModel.setting.ImageFrom = new Vision.VisionOutPutPar();
                MatchModel.setting.ImageFrom.FromVisionTaskName = MatchModel.VisionTaskName;
                MatchModel.setting.ImageFrom.FromVisionToolName = MatchModel.setting.ImageFromVisionToolName;
                MatchModel.setting.ImageFrom.FromVisionToolOutPutName = MatchModel.setting.ImageFromVisionToolOutPutName;
            }
            MatchModel.setting.ImageFrom.VisionTaskName = MatchModel.VisionTaskName;
            MatchModel.setting.ImageFrom.Type = "HalconDotNet.Hobject";
            visionOutPutParSelect1_EnV.OutPutPar = MatchModel.setting.ImageFrom;
            visionOutPutParSelect1_EnV.ShowData();




            uiCheckBox8_EnV.Checked = MatchModel.setting._Result;

            uiComboBox1_EnV.Items.Clear();
            uiComboBox3_EnV.Items.Clear();

            foreach (ROI item in MatchModel.setting.ListROI)
            {
                uiComboBox1_EnV.Items.Add(item.ROIName);
                uiComboBox3_EnV.Items.Add(item.ROIName);
            }
            uiComboBox1_EnV.Text = MatchModel.setting.ModelROIName;




            uiTrackBar8_EnV.Value = MatchModel.setting.MinContrast;

            uiTrackBar1_EnV.Value = MatchModel.setting.Contrast1;

            uiTrackBar2_EnV.Value = MatchModel.setting.Contrast2;

            uiTrackBar3_EnV.Value = MatchModel.setting.Contrast3;

            uiTrackBar4_EnV.Value = MatchModel.setting.NumLevels;

            uiTrackBar5_EnV.Value = MatchModel.setting.AngleStart;

            uiTrackBar6_EnV.Value = MatchModel.setting.AngleExtent;

            uiTrackBar7_EnV.Value = (int)(MatchModel.setting.AngleStep * 10000);

            uiComboBox4_EnV.Text = MatchModel.setting.Optimization;

            uiComboBox5_EnV.Text = MatchModel.setting.Pregeneration;

            uiComboBox6_EnV.Text = MatchModel.setting.Metric;



            uiCheckBox2_EnV.Checked = MatchModel.setting.AutoMinContrast;

            uiCheckBox3_EnV.Checked = MatchModel.setting.AutoContrast;

            uiCheckBox6_EnV.Checked = MatchModel.setting.AutoNumLevels;

            uiCheckBox4_EnV.Checked = MatchModel.setting.AutoAngleStep;

            uiCheckBox5.Checked = MatchModel.setting.showModel;
            uiCheckBox7.Checked = MatchModel.setting.showFindRegion;

            uiDoubleUpDown1.Value = MatchModel.setting.MinScore;
            uiDoubleUpDown2_EnV.Value = MatchModel.setting.NumMatches;
            uiDoubleUpDown3_EnV.Value = MatchModel.setting.Greediness;
            uiDoubleUpDown4_EnV.Value = MatchModel.setting.MaxOverlap;
            uiDoubleUpDown5_EnV.Value = MatchModel.setting.TimeOut;

            uiComboBox7_EnV.Text = MatchModel.setting.SubPixel;

            uiListBox1_EnV.Items.Clear();
            foreach (string item in MatchModel.setting.FindModelROI)
            {
                bool find = false;
                foreach (ROI temp in MatchModel.setting.ListROI)
                {
                    if (temp.ROIName == item)
                    {
                        find = true;
                        break;
                    }
                }
                if (find)
                {
                    uiListBox1_EnV.Items.Add(item);
                }

            }

            MatchModel.setting.FindModelROI.Clear();
            foreach (string item in uiListBox1_EnV.Items)
            {
                MatchModel.setting.FindModelROI.Add(item);
            }


            halconView1.ListROI = MatchModel.setting.ListROI;



            try
            {
                MatchModel.ModelImage = cMainModel.cMainModel.MainVision.DicListVisionTask[MatchModel.setting.ImageFrom.FromVisionTaskName].Find(s => s.ToolName == MatchModel.setting.ImageFrom.FromVisionToolName).ModelImage;
            }
            catch(Exception ex)
            {

            }





            if (MatchModel.himage != null)
            {
                halconView1.DispImage(MatchModel.himage);
                halconView1.FitImage();
            }


            if (uiComboBox1_EnV.Text == "" || !MatchModel.ModelImage)
            {
                uiGroupBox1.Enabled = false;

            }
            else
            {
                uiGroupBox1.Enabled = true;
            }




            //uiComboBox2.Text = MatchModel.setting.FontSize.ToString();


            setFont2.setFont = MatchModel.setting.setFontOK;
            setFont2.ShowData();

            setFont1.setFont = MatchModel.setting.setFontNG;
            setFont1.ShowData();

            Loading = false;

            cMainModel.cMainModel.EnControlsVision(this);


        }








        private void halconView1_Load(object sender, EventArgs e)
        {

        }



        private void uiCheckBox1_CheckedChanged(object sender, EventArgs e)
        {

            try
            {
                MatchModel.Enable = uiCheckBox1_EnV.Checked;

            }
            catch (Exception)
            {

            }
        }


        private void 窗口_FormClosing(object sender, FormClosingEventArgs e)
        {
        }


        private void uiButton6_Click(object sender, EventArgs e)
        {
            try
            {
                halconView1.clearMessage();
                halconView1.DispImage(MatchModel.himage);
                if (MatchModel.RunTool(halconView1))
                {
                    ShowSuccessTip("执行成功");
                }
                else
                {
                    ShowErrorTip("执行失败！");
                }

            }
            catch (Exception)
            {

            }

        }




        private void tabPage5_Click(object sender, EventArgs e)
        {

        }

        private void uiTrackBar8_ValueChanged(object sender, EventArgs e)
        {
            label1_EnV.Text = uiTrackBar8_EnV.Value.ToString();
            MatchModel.setting.MinContrast = uiTrackBar8_EnV.Value;
            ReCreateShapeModel();
        }

        private void uiTrackBar1_ValueChanged(object sender, EventArgs e)
        {
            label2_EnV.Text = uiTrackBar1_EnV.Value.ToString();
            MatchModel.setting.Contrast1 = uiTrackBar1_EnV.Value;
            if (uiTrackBar1_EnV.Value > uiTrackBar2_EnV.Value)
            {
                uiTrackBar2_EnV.Value = uiTrackBar1_EnV.Value;
            }
            ReCreateShapeModel();
        }

        private void uiTrackBar2_ValueChanged(object sender, EventArgs e)
        {
            label3_EnV.Text = uiTrackBar2_EnV.Value.ToString();
            MatchModel.setting.Contrast2 = uiTrackBar2_EnV.Value;
            if (uiTrackBar2_EnV.Value < uiTrackBar1_EnV.Value)
            {
                uiTrackBar1_EnV.Value = uiTrackBar2_EnV.Value;
            }
            ReCreateShapeModel();
        }

        private void uiTrackBar3_ValueChanged(object sender, EventArgs e)
        {
            label4_EnV.Text = uiTrackBar3_EnV.Value.ToString();
            MatchModel.setting.Contrast3 = uiTrackBar3_EnV.Value;
            ReCreateShapeModel();
        }

        private void uiTrackBar4_ValueChanged(object sender, EventArgs e)
        {
            label16_EnV.Text = uiTrackBar4_EnV.Value.ToString();
            MatchModel.setting.NumLevels = uiTrackBar4_EnV.Value;
            ReCreateShapeModel();
        }

        private void uiTrackBar5_ValueChanged(object sender, EventArgs e)
        {
            label11_EnV.Text = uiTrackBar5_EnV.Value.ToString();
            MatchModel.setting.AngleStart = uiTrackBar5_EnV.Value;
            ReCreateShapeModel();
        }

        private void uiTrackBar6_ValueChanged(object sender, EventArgs e)
        {
            label12_EnV.Text = uiTrackBar6_EnV.Value.ToString();
            MatchModel.setting.AngleExtent = uiTrackBar6_EnV.Value;
            ReCreateShapeModel();
        }

        private void uiTrackBar7_ValueChanged(object sender, EventArgs e)
        {
            label14_EnV.Text = ((double)uiTrackBar7_EnV.Value / 10000).ToString();
            MatchModel.setting.AngleStep = (double)uiTrackBar7_EnV.Value / 10000;
            ReCreateShapeModel();
        }

        private void uiComboBox4_SelectedIndexChanged(object sender, EventArgs e)
        {
            MatchModel.setting.Optimization = uiComboBox4_EnV.Text;
            ReCreateShapeModel();
        }

        private void uiComboBox5_SelectedIndexChanged(object sender, EventArgs e)
        {
            MatchModel.setting.Pregeneration = uiComboBox5_EnV.Text;
            ReCreateShapeModel();
        }

        private void uiComboBox6_SelectedIndexChanged(object sender, EventArgs e)
        {
            MatchModel.setting.Metric = uiComboBox6_EnV.Text;
            ReCreateShapeModel();
        }

        private void uiCheckBox2_CheckedChanged(object sender, EventArgs e)
        {
            MatchModel.setting.AutoMinContrast = uiCheckBox2_EnV.Checked;
            if (uiCheckBox2_EnV.Checked)
            {
                uiTrackBar8_EnV.Enabled = false;
            }
            else
            {
                uiTrackBar8_EnV.Enabled = true;

            }
            ReCreateShapeModel();

        }

        private void uiCheckBox3_CheckedChanged(object sender, EventArgs e)
        {
            MatchModel.setting.AutoContrast = uiCheckBox3_EnV.Checked;
            if (uiCheckBox3_EnV.Checked)
            {
                uiTrackBar1_EnV.Enabled = false;
                uiTrackBar2_EnV.Enabled = false;
                uiTrackBar3_EnV.Enabled = false;
            }
            else
            {
                uiTrackBar1_EnV.Enabled = true;
                uiTrackBar2_EnV.Enabled = true;
                uiTrackBar3_EnV.Enabled = true;
            }
            ReCreateShapeModel();
        }

        private void uiCheckBox6_CheckedChanged(object sender, EventArgs e)
        {
            MatchModel.setting.AutoNumLevels = uiCheckBox6_EnV.Checked;
            if (uiCheckBox6_EnV.Checked)
            {
                uiTrackBar4_EnV.Enabled = false;
            }
            else
            {
                uiTrackBar4_EnV.Enabled = true;
            }
            ReCreateShapeModel();
        }

        private void uiCheckBox4_CheckedChanged(object sender, EventArgs e)
        {
            MatchModel.setting.AutoAngleStep = uiCheckBox4_EnV.Checked;
            if (uiCheckBox4_EnV.Checked)
            {
                uiTrackBar7_EnV.Enabled = false;
            }
            else
            {
                uiTrackBar7_EnV.Enabled = true;
            }
            ReCreateShapeModel();
        }

        private void uiButton1_Click(object sender, EventArgs e)
        {
            ReCreateShapeModel();
            ShowSuccessTip("模板创建成功！");
        }



        void ReCreateShapeModel()
        {
            if (Loading)
            {
                return;
            }

            halconView1.DispImage(MatchModel.himage);
            if (MatchModel.setting.DicROI.ContainsKey(uiComboBox1_EnV.Text))
            {
                MatchModel.CreateShapeModel(MatchModel.himage, MatchModel.setting.DicROI[uiComboBox1_EnV.Text].Region, halconView1);
            }
            else
            {
                ShowErrorTip("选择的ROI名称不存在，请重新选择后再创建模板");
            }
        }



        private void uiComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            MatchModel.setting.ModelROIName = uiComboBox1_EnV.Text;
            if (uiComboBox1_EnV.Text == "" || !MatchModel.ModelImage)
            {
                uiGroupBox1.Enabled = false;

            }
            else
            {
                uiGroupBox1.Enabled = true;
            }


        }

        private void uiComboBox1_Click(object sender, EventArgs e)
        {

        }

        private void uiComboBox1_MouseClick(object sender, MouseEventArgs e)
        {
            uiComboBox1_EnV.Items.Clear();

            foreach (ROI item in MatchModel.setting.ListROI)
            {
                uiComboBox1_EnV.Items.Add(item.ROIName);

            }
        }

        private void uiButton3_Click(object sender, EventArgs e)
        {
            if (uiComboBox3_EnV.Text != "")
            {
                if (MatchModel.setting.FindModelROI.IndexOf(uiComboBox3_EnV.Text) == -1)
                {
                    MatchModel.setting.FindModelROI.Add(uiComboBox3_EnV.Text);
                    uiListBox1_EnV.Items.Clear();
                    foreach (string item in MatchModel.setting.FindModelROI)
                    {
                        uiListBox1_EnV.Items.Add(item);
                    }
                }
                else
                {
                    ShowWarningTip("该区域已存在，请勿重复添加！");
                }



            }
            else
            {
                ShowWarningTip("不能添加空的区域！");
            }

        }

        private void uiButton4_Click(object sender, EventArgs e)
        {
            MatchModel.setting.FindModelROI.Remove(uiComboBox3_EnV.Text);
            uiListBox1_EnV.Items.Clear();
            foreach (string item in MatchModel.setting.FindModelROI)
            {
                uiListBox1_EnV.Items.Add(item);
            }
        }

        private void uiComboBox3_MouseClick(object sender, MouseEventArgs e)
        {
            uiComboBox3_EnV.Items.Clear();

            foreach (ROI item in MatchModel.setting.ListROI)
            {
                uiComboBox3_EnV.Items.Add(item.ROIName);

            }
        }

        private void uiCheckBox5_CheckedChanged(object sender, EventArgs e)
        {
            MatchModel.setting.showModel = uiCheckBox5.Checked;
        }

        private void uiDoubleUpDown1_ValueChanged(object sender, double value)
        {
            if (uiDoubleUpDown1.Value < 0.1)
            {
                uiDoubleUpDown1.Value = 0.1;
            }
            MatchModel.setting.MinScore = uiDoubleUpDown1.Value;
            try
            {
                halconView1.DispImage(MatchModel.himage);
                halconView1.clearMessage();
                MatchModel.RunTool(halconView1);


            }
            catch (Exception)
            {

            }
        }

        private void uiDoubleUpDown2_ValueChanged(object sender, double value)
        {
            if (uiDoubleUpDown2_EnV.Value < 0)
            {
                uiDoubleUpDown2_EnV.Value = 0;
            }
            MatchModel.setting.NumMatches = (int)uiDoubleUpDown2_EnV.Value;
            try
            {
                halconView1.clearMessage();
                halconView1.DispImage(MatchModel.himage);
                MatchModel.RunTool(halconView1);

            }
            catch (Exception)
            {

            }
        }

        private void uiDoubleUpDown3_ValueChanged(object sender, double value)
        {
            if (uiDoubleUpDown3_EnV.Value < 0)
            {
                uiDoubleUpDown3_EnV.Value = 0.1;
            }
            MatchModel.setting.Greediness = uiDoubleUpDown3_EnV.Value;
            try
            {
                halconView1.clearMessage();
                halconView1.DispImage(MatchModel.himage);
                MatchModel.RunTool(halconView1);

            }
            catch (Exception)
            {

            }
        }

        private void uiDoubleUpDown4_ValueChanged(object sender, double value)
        {
            if (uiDoubleUpDown4_EnV.Value < 0)
            {
                uiDoubleUpDown4_EnV.Value = 0.1;
            }
            MatchModel.setting.MaxOverlap = uiDoubleUpDown4_EnV.Value;
            try
            {
                halconView1.clearMessage();
                halconView1.DispImage(MatchModel.himage);
                MatchModel.RunTool(halconView1);

            }
            catch (Exception)
            {

            }
        }

        private void uiDoubleUpDown5_ValueChanged(object sender, double value)
        {

            if (uiDoubleUpDown5_EnV.Value < 0)
            {
                uiDoubleUpDown5_EnV.Value = 0;
            }
            MatchModel.setting.TimeOut = (int)uiDoubleUpDown5_EnV.Value;
            try
            {
                halconView1.clearMessage();
                halconView1.DispImage(MatchModel.himage);
                MatchModel.RunTool(halconView1);


            }
            catch (Exception)
            {

            }
        }

        private void uiComboBox7_SelectedIndexChanged(object sender, EventArgs e)
        {
            MatchModel.setting.SubPixel = uiComboBox7_EnV.Text;
            try
            {
                halconView1.clearMessage();
                halconView1.DispImage(MatchModel.himage);
                MatchModel.RunTool(halconView1);

            }
            catch (Exception)
            {

            }
        }

        private void uiButton2_Click(object sender, EventArgs e)
        {
            try
            {
                string Folder = cMainModel.cMainModel.setting.SystemSettingFolder + "视觉参数\\" + MatchModel.VisionTaskName + "\\" + MatchModel.ToolName + "\\";
                if (Directory.Exists(Folder) == false)
                {
                    Directory.CreateDirectory(Folder);
                }

                HOperatorSet.WriteImage(MatchModel.himage, "bmp", 0, Folder + "\\Model");
                MessageBox.Show("模板图像注册成功！");
            }
            catch (Exception)
            {
                MessageBox.Show("模板图像注册失败！");
            }



        }

        private void uiButton5_Click(object sender, EventArgs e)
        {
            try
            {
                string Folder = cMainModel.cMainModel.setting.SystemSettingFolder + "视觉参数\\" + MatchModel.VisionTaskName + "\\" + MatchModel.ToolName + "\\Model.bmp";
                HOperatorSet.ReadImage(out MatchModel.himage, Folder);
                halconView1.DispImage(MatchModel.himage);
                halconView1.FitImage();

                uiGroupBox1.Enabled = true;
            }
            catch (Exception)
            {

            }
        }

        private void uiCheckBox7_CheckedChanged(object sender, EventArgs e)
        {
            MatchModel.setting.showFindRegion = uiCheckBox7.Checked;
        }

        private void uiTextBox1_TextChanged(object sender, EventArgs e)
        {
            foreach (VisionTaskBase item in cMainModel.cMainModel.MainVision.DicListVisionTask[MatchModel.VisionTaskName])
            {
                if (item.ToolName == uiTextBox1_EnV.Text && item.ToolName != MatchModel.ToolName)
                {
                    MessageBox.Show("命名与其他工具名称重复！");
                    return;
                }
            }
            MatchModel.ToolName = uiTextBox1_EnV.Text;
        }

        private void uiButton7_Click(object sender, EventArgs e)
        {
            VisionOutPut visionOutPut = new VisionOutPut();
            visionOutPut.VisionTaskName = MatchModel.VisionTaskName;
            visionOutPut.VisionToolName = MatchModel.ToolName;
            visionOutPut.ShowDialog();
        }





        private void uiCheckBox8_CheckedChanged(object sender, EventArgs e)
        {
            MatchModel.setting._Result = uiCheckBox8_EnV.Checked;
        }

        private void uiListBox1_ItemClick(object sender, EventArgs e)
        {

        }

        private void uiListBox1_MouseClick(object sender, MouseEventArgs e)
        {

        }

        private void halconView1_UserControlDelBtnClicked(object sender, EventArgs e)
        {
            try
            {
            reCheck:
                foreach (string item in uiListBox1_EnV.Items)
                {
                    if (!MatchModel.setting.DicROI.ContainsKey(item))
                    {
                        uiListBox1_EnV.Items.Remove(item);
                        goto reCheck;
                    }
                }
            }
            catch (Exception)
            {


            }
        }

        private void visionOutPutParSelect1_eButtonClick(object sender, EventArgs e)
        {
            try
            {
                MatchModel.himage = cMainModel.cMainModel.MainVision.DicListVisionTask[MatchModel.setting.ImageFrom.FromVisionTaskName].Find(s => s.ToolName == MatchModel.setting.ImageFrom.FromVisionToolName).VisionOutPut[MatchModel.setting.ImageFrom.FromVisionToolOutPutName];
                if (MatchModel.himage != null)
                {
                    halconView1.DispImage(MatchModel.himage);
                    halconView1.FitImage();
                }
            }
            catch (Exception)
            {


            }

        }
    }
}
