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
using static cUserForm.Ini;
using static cMainModel.Vision;
using System.Globalization;
using System.Runtime.CompilerServices;
//using static NPOI.XSSF.UserModel.Charts.XSSFLineChartData<Tx, Ty>;;
using System.Numerics;


namespace cUserForm
{
    public partial class Form1 : UIPage
    {

        private System.Timers.Timer DisplayData_Timer;
        public Thread dispense_Therad, fit_Thread;
        public Num num = new Num();
        private string folderPath = @"D:\设备参数\运行Log文件";

        public Form1()
        {
            InitializeComponent();
            LogAuto.Init(new List<UIRichTextBox>()
            {
                uiRichTextBox1, uiRichTextBox2, uiRichTextBox3,

            });

        }
        private void Form1_Load(object sender, EventArgs e)
        {
            if (cUserForm.setting == null)
            {
                cUserForm.setting = new Setting();
                cUserForm.setting = cUserForm.setting.Load();
            }
            timer1.Interval = 500;
            timer1.Start();



            #region 线程

            if (dispense_Therad == null)
            {
                dispense_Therad = new Thread(new ThreadStart(DispenseVision));
                if (!dispense_Therad.IsAlive)
                {
                    dispense_Therad.Priority = ThreadPriority.Highest;
                    dispense_Therad.IsBackground = true;
                    dispense_Therad.Start();
                }
            }

            if (fit_Thread == null)
            {
                fit_Thread = new Thread(new ThreadStart(FitThicknessThread));
                if (!fit_Thread.IsAlive)
                {
                    fit_Thread.Priority = ThreadPriority.Highest;
                    fit_Thread.IsBackground = true;
                    fit_Thread.Start();
                }
            }
            #endregion



           ckb_UP1.Checked= cUserForm.setting.EnUp1 ;
            ckb_UP2.Checked = cUserForm.setting.EnUp2;
            ckb_UP3.Checked = cUserForm.setting.EnUp3;
            ckb_UP4.Checked = cUserForm.setting.EnUp4;
            UP1_X.Text = cUserForm.setting.Up1_X.ToString("f4");
            UP1_Y.Text = cUserForm.setting.Up1_Y.ToString("f4");
            UP2_X.Text = cUserForm.setting.Up2_X.ToString("f4");
            UP2_Y.Text = cUserForm.setting.Up2_Y.ToString("f4");
            UP3_X.Text = cUserForm.setting.Up3_X.ToString("f4");
            UP3_Y.Text = cUserForm.setting.Up3_Y.ToString("f4");
            UP4_X.Text = cUserForm.setting.Up4_X.ToString("f4");
            UP4_Y.Text = cUserForm.setting.Up4_Y.ToString("f4");


            ckb_Down1.Checked = cUserForm.setting.EnDown1;
            ckb_Down2.Checked = cUserForm.setting.EnDown2;
            ckb_Down3.Checked = cUserForm.setting.EnDown3;
            ckb_Down4.Checked = cUserForm.setting.EnDown4;
            Down1_X.Text = cUserForm.setting.Down1_X.ToString("f4");
            Down1_Y.Text = cUserForm.setting.Down1_Y.ToString("f4");
            Down2_X.Text = cUserForm.setting.Down2_X.ToString("f4");
            Down2_Y.Text = cUserForm.setting.Down2_Y.ToString("f4");
            Down3_X.Text = cUserForm.setting.Down3_X.ToString("f4");
            Down3_Y.Text = cUserForm.setting.Down3_Y.ToString("f4");
            Down4_X.Text = cUserForm.setting.Down4_X.ToString("f4");
            Down4_Y.Text = cUserForm.setting.Down4_Y.ToString("f4");


            textBox5.Text= cUserForm.setting.StandardThickness.ToString();

            BindingSource bs = new BindingSource();
            bs.DataSource = cUserForm.setting.DicPar.Values;
            dataGridView1.DataSource = bs;

            DisplayData_Timer = new System.Timers.Timer();
            DisplayData_Timer.AutoReset = false;
            DisplayData_Timer.Elapsed += timer1_Tick;
            DisplayData_Timer.Enabled = true;

            // DeleteAutomaticallyLog(folderPath, Convert.ToInt32(cUserForm.setting.saveDays));
            textBox2.Text = cUserForm.setting.saveDays.ToString();

        }

        /// <summary>
        /// 点胶视觉任务
        /// </summary>
        public void DispenseVision()
        {

            if (cMainModel.Setting.ListCommunicationBase.ContainsKey("点胶机"))//判断点胶机是否存在
            {

                if (cMainModel.Setting.ListCommunicationBase["点胶机"].bInitOK)//判断点胶机通讯是否连接上
                {
                    LogAuto.Notify("点胶机连接成功", LogName.点胶机);

                    try
                    {

                        while (!MachineStatus.bCloseing)
                        {
                            if (!MachineStatus.bAuto)
                            {
                                Thread.Sleep(50);
                                continue;
                            }

                            //点胶机触发视觉拍照
                            string trigger = cMainModel.Setting.DicDyCommunication["点胶机"].Read();
                            trigger = trigger.Replace('\r', ' ');//去掉 '\r',  变成空格 ' '。
                            trigger = trigger.Replace('\n', ' ');//去掉 '\n',  变成空格 ' '。
                            trigger = trigger.Replace(" ", "");//空格" "去掉变成""。
                            if (trigger == "Trigger")
                            {

                                bool status = cMainModel.cMainModel.MainVision.RunVisionTask("点胶定位视觉任务1", halconView1);
                                if (status)
                                {
                                    //cMainModel.Setting.DicDyCommunication["点胶机"].Write("OK,0,0,0");
                                    //double round_X = cMainModel.cMainModel.MainVision.DicListVisionTask["点胶定位视觉任务"].Find(s => s.ToolName == "找圆1").VisionOutPut["圆1_X"];
                                    //double round_Y = cMainModel.cMainModel.MainVision.DicListVisionTask["点胶定位视觉任务"].Find(s => s.ToolName == "找圆1").VisionOutPut["圆1_Y"];

                                    //double round_X = cMainModel.cMainModel.MainVision.DicListVisionTask["点胶定位视觉任务"].Find(s => s.ToolName == "找交点1").VisionOutPut["中心点_X"];
                                    //double round_Y = cMainModel.cMainModel.MainVision.DicListVisionTask["点胶定位视觉任务"].Find(s => s.ToolName == "找交点1").VisionOutPut["中心点_Y"];
                                    //double Angle = cMainModel.cMainModel.MainVision.DicListVisionTask["点胶定位视觉任务"].Find(s => s.ToolName == "2D测量2").VisionOutPut["角度"];

                                    double round_X = cMainModel.cMainModel.MainVision.DicListVisionTask["点胶定位视觉任务1"].Find(s => s.ToolName == "形状匹配1").VisionOutPut["矩形1_X"];
                                    double round_Y = cMainModel.cMainModel.MainVision.DicListVisionTask["点胶定位视觉任务1"].Find(s => s.ToolName == "形状匹配1").VisionOutPut["矩形1_Y"];
                                    double Angle = cMainModel.cMainModel.MainVision.DicListVisionTask["点胶定位视觉任务1"].Find(s => s.ToolName == "形状匹配1").VisionOutPut["矩形1_角度"];


                                    //将数据写入
                                    cMainModel.Setting.DicDyCommunication["点胶机"].Write($"OK,round_X:{round_X.ToString("0.000")},round_Y:{round_Y.ToString("0.000")},Angle:{Angle.ToString("0.000")}");
                                    LogAuto.Notify($"数据发送给点胶机完成：OK,round_X:{round_X.ToString("0.000")}  round_Y:{round_Y.ToString("0.000")}  Angle:{Angle.ToString("0.000")}", LogName.点胶机);

                                }
                                else
                                {
                                    cMainModel.Setting.DicDyCommunication["点胶机"].Write("NG,0,0,0");
                                }

                            }

                        }

                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"设备状态异常{ex.Message}", "异常提示！");
                    }
                }
                else
                {

                    LogAuto.Notify("点胶机连接失败！！！", LogName.点胶机);
                    //ShowErrorTip("点胶机通讯连接失败！！！");
                }
            }
            else
            {
                LogAuto.Notify("点胶机不存在", LogName.点胶机);
                ShowErrorTip("点胶机不存在！！！");
            }

        }

        /// <summary>
        /// 贴合测厚任务
        /// </summary>
        public void FitThicknessThread()
        {
            if (cMainModel.Setting.ListCommunicationBase.ContainsKey("PLC"))
            {
                if (cMainModel.Setting.ListCommunicationBase["PLC"].bInitOK)
                {

                    LogAuto.Notify("PLC连接成功！！！", LogName.PLC);
                    try
                    {
                        while (!MachineStatus.bCloseing)
                        {
                            if (!MachineStatus.bAuto)//如果是自动状态将会一直读取视觉任务
                            {
                                Thread.Sleep(50);
                                continue;
                            }

                            //cMainModel.Setting.ListCommunicationBase["PLC"].WriteShortData(0, 1);//WriteShortData(0, 1) 写入 :0为地址，1为数值 

                            //【1】移动对位和仰拍对位
                            short CounterpointTrigger = cMainModel.Setting.ListCommunicationBase["PLC"].ReadShortData((ushort)cUserForm.setting.DicPar["相机1指令触发视觉拍照"].Address);//读取地址0的数值
                            if (CounterpointTrigger == Convert.ToInt16(cUserForm.setting.DicPar["相机1指令触发视觉拍照"].Value)) //触发执行视觉任务
                            {

                                //将触发数值归零
                                cMainModel.Setting.ListCommunicationBase["PLC"].WriteShortData((ushort)cUserForm.setting.DicPar["相机1指令触发视觉拍照"].Address, 0);
                                bool status = cMainModel.cMainModel.MainVision.RunVisionTask("点胶定位视觉任务1", halconView1);
                                if (status)
                                {

                                    //获得视觉任务的具体值
                                    double X = cMainModel.cMainModel.MainVision.DicListVisionTask["点胶定位视觉任务1"].Find(s => s.ToolName == "形状匹配1").VisionOutPut["矩形1_X"];
                                    double Y = cMainModel.cMainModel.MainVision.DicListVisionTask["点胶定位视觉任务1"].Find(s => s.ToolName == "形状匹配1").VisionOutPut["矩形1_Y"];
                                    double Angle = cMainModel.cMainModel.MainVision.DicListVisionTask["点胶定位视觉任务1"].Find(s => s.ToolName == "形状匹配1").VisionOutPut["矩形1_角度"];

                                    //移动对位 X Y Angle
                                    cMainModel.Setting.ListCommunicationBase["PLC"].WriteFloatData((ushort)cUserForm.setting.DicPar["Lens1_X方向CCD反馈值"].Address, (float)X);//写入浮点数
                                    cMainModel.Setting.ListCommunicationBase["PLC"].WriteFloatData((ushort)cUserForm.setting.DicPar["Lens1_Y方向CCD反馈值"].Address, (float)Y);//写入浮点数
                                    cMainModel.Setting.ListCommunicationBase["PLC"].WriteFloatData((ushort)cUserForm.setting.DicPar["Lens1_Q方向CCD反馈值"].Address, (float)Angle);//写入浮点数
                                    LogAuto.Notify($"透镜1对位数据发送给PLC完成：OK,X:{X.ToString("0.000")}  Y:{Y.ToString("0.000")}  Angle:{Angle.ToString("0.000")}", LogName.PLC);


                                    //仰拍对位 X Y Angle
                                    cMainModel.Setting.ListCommunicationBase["PLC"].WriteFloatData((ushort)cUserForm.setting.DicPar["Lens2_X方向CCD反馈值"].Address, (float)X);//写入浮点数
                                    cMainModel.Setting.ListCommunicationBase["PLC"].WriteFloatData((ushort)cUserForm.setting.DicPar["Lens2_Y方向CCD反馈值"].Address, (float)Y);//写入浮点数
                                    cMainModel.Setting.ListCommunicationBase["PLC"].WriteFloatData((ushort)cUserForm.setting.DicPar["Lens2_Q方向CCD反馈值"].Address, (float)Angle);//写入浮点数
                                    LogAuto.Notify($"透镜2对位数据发送给PLC完成：OK,X:{X.ToString("0.000")}  Y:{Y.ToString("0.000")}  Angle:{Angle.ToString("0.000")}", LogName.PLC);

                                    //写入给PLC，告诉PLC触发视觉拍照完成
                                    //cMainModel.Setting.ListCommunicationBase["PLC"].WriteShortData((ushort)cUserForm.setting.DicPar["触发视觉拍照完成"].Address,Convert.ToInt16(cUserForm.setting.DicPar["触发视觉拍照完成"].Value));
                                    LogAuto.Notify($"透镜对位完成", LogName.PLC);


                                }
                            }

                            //【2】角度测量
                            //(上镜片角度测量)
                            //PLC ==》PC 触发角度测量
                            short UpAngleTrigger = cMainModel.Setting.ListCommunicationBase["PLC"].ReadShortData((ushort)cUserForm.setting.DicPar["相机1指令上激光触发角度测量"].Address);
                            if (UpAngleTrigger == Convert.ToInt16(cUserForm.setting.DicPar["相机1指令上激光触发角度测量"].Value))
                            {
                                //将触发数值归零
                                cMainModel.Setting.ListCommunicationBase["PLC"].WriteShortData((ushort)cUserForm.setting.DicPar["相机1指令上激光触发角度测量"].Address, 0);//
                                double Ra, Rb;
                                if (GetLaserAngle(out Ra, out Rb))
                                {
                                    LogAuto.Notify($"上镜片激光测量角度RA的值为:{Ra.ToString("0.000")}", LogName.PLC);
                                    LogAuto.Notify($"上镜片激光测量角度RB的值为:{Rb.ToString("0.000")}", LogName.PLC);

                                    //将测出来的角度值发给PLC
                                    cMainModel.Setting.ListCommunicationBase["PLC"].WriteIntData((ushort)cUserForm.setting.DicPar["上激光RA_方向CCD反馈的角度值"].Address, (int)(Ra*1000));
                                    LogAuto.Notify("上激光角度RA测量完成", LogName.PLC);

                                    //将测出来的角度值发给PLC
                                    cMainModel.Setting.ListCommunicationBase["PLC"].WriteIntData((ushort)cUserForm.setting.DicPar["上激光RB_方向CCD反馈的角度值"].Address, (int)(Rb*1000));
                                    LogAuto.Notify("上激光角度RB测量完成", LogName.PLC);

                                    //告诉PLC执行完成 并发数值1给PLC
                                    cMainModel.Setting.ListCommunicationBase["PLC"].WriteShortData((ushort)cUserForm.setting.DicPar["上激光触发角度测量完成"].Address, Convert.ToInt16(cUserForm.setting.DicPar["上激光触发角度测量完成"].Value));
                                    LogAuto.Notify("上镜片激光角度RA,RB测量完成", LogName.PLC);
                                }

                            }

                            //(下镜片角度测量)
                            short DownAngleTrigger = cMainModel.Setting.ListCommunicationBase["PLC"].ReadShortData((ushort)cUserForm.setting.DicPar["相机1指令下激光触发角度测量"].Address);
                            if (DownAngleTrigger == Convert.ToInt16(cUserForm.setting.DicPar["相机1指令下激光触发角度测量"].Value))
                            {
                                //将触发数值归零
                                cMainModel.Setting.ListCommunicationBase["PLC"].WriteShortData((ushort)cUserForm.setting.DicPar["相机1指令下激光触发角度测量"].Address, 0);
                                double Ra, Rb;
                                if (GetDownLaserAngle(out Ra, out Rb))
                                {
                                    //将测出来的角度值发给PLC
                                    cMainModel.Setting.ListCommunicationBase["PLC"].WriteIntData((ushort)cUserForm.setting.DicPar["下激光RA_方向CCD反馈的角度值"].Address, (int)(Ra * 1000));
                                    LogAuto.Notify("下激光角度RA测量完成", LogName.PLC);

                                    //将测出来的角度值发给PLC
                                    cMainModel.Setting.ListCommunicationBase["PLC"].WriteIntData((ushort)cUserForm.setting.DicPar["下激光RB_方向CCD反馈的角度值"].Address, (int)(Rb * 1000));
                                    LogAuto.Notify("下激光角度RB测量完成", LogName.PLC);

                                    //告诉PLC执行完成 并发数值1给PLC
                                    cMainModel.Setting.ListCommunicationBase["PLC"].WriteShortData((ushort)cUserForm.setting.DicPar["下激光触发角度测量完成"].Address, Convert.ToInt16(cUserForm.setting.DicPar["下激光触发角度测量完成"].Value));
                                    LogAuto.Notify("下镜片激光角度RA,RB测量完成", LogName.PLC);
                                }

                            }


                            //【3】镜片激光测厚
                            //(上镜片测厚)
                            // PLC==》PC 触发上镜片激光测厚 读入PLC第30个地址的值
                            //short UpThickTrigger = cMainModel.Setting.ListCommunicationBase["PLC"].ReadShortData((ushort)cUserForm.setting.DicPar["上镜片触发激光测厚"].Address);
                            //if (UpThickTrigger == Convert.ToInt16(cUserForm.setting.DicPar["上镜片触发激光测厚"].Value))
                            //{
                            //    //将触发数值归零
                            //    cMainModel.Setting.ListCommunicationBase["PLC"].WriteShortData((ushort)cUserForm.setting.DicPar["上镜片触发激光测厚"].Address, 0);

                            //    double UpThick = GetLaserThick();
                            //    LogAuto.Notify($"上镜片激光测量厚度的值为:{UpThick.ToString("0.000")}", LogName.PLC);
                            //    //将测量出来的厚度值发给PLC
                            //    cMainModel.Setting.ListCommunicationBase["PLC"].WriteFloatData((ushort)cUserForm.setting.DicPar["上镜片激光测厚值"].Address, (float)UpThick);
                            //    //告诉PLC执行完成 并发数值1给PLC
                            //    cMainModel.Setting.ListCommunicationBase["PLC"].WriteShortData((ushort)cUserForm.setting.DicPar["上镜片触发激光测厚完成"].Address, Convert.ToInt16(cUserForm.setting.DicPar["上镜片触发激光测厚完成"].Value));
                            //    LogAuto.Notify($"上镜片激光测厚完成", LogName.PLC);

                            //}

                            ////(下镜片测厚)
                            //short DownThickTrigger = cMainModel.Setting.ListCommunicationBase["PLC"].ReadShortData((ushort)cUserForm.setting.DicPar["下镜片触发激光测厚"].Address);
                            //if (DownThickTrigger == Convert.ToInt16(cUserForm.setting.DicPar["下镜片触发激光测厚"].Value))
                            //{
                            //    //将触发数值归零
                            //    cMainModel.Setting.ListCommunicationBase["PLC"].WriteShortData((ushort)cUserForm.setting.DicPar["下镜片触发激光测厚"].Address, 0);

                            //    double DownThick = GetLaserThick();
                            //    LogAuto.Notify($"下镜片激光测量厚度的值为:{DownThick.ToString("0.00")}", LogName.PLC);
                            //    cMainModel.Setting.ListCommunicationBase["PLC"].WriteFloatData((ushort)cUserForm.setting.DicPar["下镜片激光测厚值"].Address, (float)DownThick);
                            //    //告诉PLC执行完成 并发数值1给PLC
                            //    cMainModel.Setting.ListCommunicationBase["PLC"].WriteShortData((ushort)cUserForm.setting.DicPar["下镜片触发激光测厚完成"].Address, Convert.ToInt16(cUserForm.setting.DicPar["下镜片触发激光测厚完成"].Value));
                            //    LogAuto.Notify($"下镜片激光测厚完成", LogName.PLC);
                            //}


                            //(胶合完成后测厚)
                            short ThickTrigger = cMainModel.Setting.ListCommunicationBase["PLC"].ReadShortData((ushort)cUserForm.setting.DicPar["相机1指令触发激光测厚"].Address);
                            if (ThickTrigger == Convert.ToInt16(cUserForm.setting.DicPar["相机1指令触发激光测厚"].Value))
                            {
                                //将触发数值归零
                                cMainModel.Setting.ListCommunicationBase["PLC"].WriteShortData((ushort)cUserForm.setting.DicPar["相机1指令触发激光测厚"].Address, 0);

                                double PlywoodThick = GetLaserThick();
                                LogAuto.Notify($"激光测厚的值为:{PlywoodThick.ToString("0.00")}", LogName.PLC);
                                //将测量出来的厚度值发给PLC
                                cMainModel.Setting.ListCommunicationBase["PLC"].WriteFloatData((ushort)cUserForm.setting.DicPar["Z方向CCD反馈厚度值"].Address, (float)PlywoodThick);
                                //告诉PLC执行完成 并发数值1给PLC
                                //cMainModel.Setting.ListCommunicationBase["PLC"].WriteShortData((ushort)cUserForm.setting.DicPar["Z反向CCD激光测厚反馈值"].Address, Convert.ToInt16(cUserForm.setting.DicPar["胶合完成后触发激光测厚完成"].Value));
                                LogAuto.Notify($"激光测厚完成", LogName.PLC);

                            }

                        }

                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"异常：{ex.Message}");
                    }
                }
                else
                {
                    LogAuto.Notify("PLC连接失败！！！", LogName.PLC);
                    //ShowErrorTip("PLC通讯连接失败！！！");
                }

            }
            else
            {
                LogAuto.Notify("PLC不存在！！！", LogName.PLC);
                ShowErrorTip("PLC不存在！！！");
            }

        }

        /// <summary>
        /// 获得角度的值
        /// </summary>
        /// <returns></returns>
        public bool GetLaserAngle(out double Ra,out double Rb)
        {
            try
            {
                if (Method.ReadUpLaser(out float[] x, out float[] y, out float[] z))
                {
                    Method.RaRb(x, y, z, out Ra, out Rb);
                    Ra = Ra - 90;
                    Rb = 90 - Rb;
                    return true;
                }
                else
                {
                    Ra = 0;
                    Rb = 0;
                    ShowErrorTip("运算出错，请检查激光数量是否少于3个！");
                    return false;
                }
            }
            catch (Exception)
            {
                Ra = 0;
                Rb = 0;
                return false;
            }
            

            
        }


        /// <summary>
        /// 获得角度的值
        /// </summary>
        /// <returns></returns>
        public bool GetDownLaserAngle(out double Ra, out double Rb)
        {
            try
            {
                if (Method.ReadDownLaser(out float[] x, out float[] y, out float[] z))
                {
                    Method.RaRb(x, y, z, out Ra, out Rb);
                    Ra = Ra - 90;
                    Rb = 90 - Rb;
                    return true;
                }
                else
                {
                    Ra = 0;
                    Rb = 0;
                    ShowErrorTip("运算出错，请检查激光数量是否少于3个！");
                    return false;
                }
            }
            catch (Exception)
            {
                Ra = 0;
                Rb = 0;
                return false;
            }



        }

        /// <summary>
        /// 获得厚度的值
        /// </summary>
        /// <returns></returns>
        public double GetLaserThick()
        {
            //具体厚度值从激光获取数据
            return 99;
        }

        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button2_Click(object sender, EventArgs e)
        {
            Par par1 = new Par();
            par1.Name = textBox1.Text;
            par1.Address = 0;
            if (!string.IsNullOrWhiteSpace(textBox1.Text))
            {
                if (!cUserForm.setting.DicPar.ContainsKey(par1.Name))
                {
                    cUserForm.setting.DicPar.Add(par1.Name, par1);
                    ShowSuccessTip("新增成功！" + par1.Name);
                }
                else
                {
                    ShowErrorTip("该名称已存在！");
                }
            }
            else
            {
                ShowErrorTip("新增名称不能为空！");
            }

            BindingSource bs = new BindingSource();
            bs.DataSource = cUserForm.setting.DicPar.Values;
            dataGridView1.DataSource = bs;
        }

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button3_Click(object sender, EventArgs e)
        {
            if (cUserForm.setting.DicPar.ContainsKey(textBox1.Text))
            {
                cUserForm.setting.DicPar.Remove(textBox1.Text);
                ShowSuccessTip("删除成功！" + textBox1.Text);
                this.textBox1.Clear();
            }
            else
            {
                ShowErrorTip("该名称不存在！");
            }

            BindingSource bs = new BindingSource();
            bs.DataSource = cUserForm.setting.DicPar.Values;
            dataGridView1.DataSource = bs;

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            try
            {
                Thread.Sleep(100);
                SetLabelText(lb_OKNum, num.DispenseNumOK.ToString());
                SetLabelText(lb_NGNum, num.DispenseNumNG.ToString());

            }
            catch (Exception ex)
            {

                MessageBox.Show("异常：" + ex.Message);

            }


        }
        /// <summary>
        /// NG数量清零
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button4_Click(object sender, EventArgs e)
        {
            num.DispenseNumNG = 0;
        }

        /// <summary>
        /// OK数量清零
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button1_Click(object sender, EventArgs e)
        {
            num.DispenseNumOK = 0;
        }

        private void SetLabelText(Label label, string text)
        {
            if (label.InvokeRequired)
            {
                this.BeginInvoke(new Action(() => { label.Text = text; }));
            }
            else
            {
                label.Text = text;
            }
        }
        /// <summary>
        /// 单击 行，显示到TextBox控件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void dataGridView1_MouseClick(object sender, MouseEventArgs e)
        {
            try
            {
                //【方法一】
                //textBox1.Text = dataGridView1.Rows[dataGridView1.CurrentRow.Index].Cells["名称"].Value.ToString();

                //【二】
                //检查是否有行被选中
                if (dataGridView1.HitTest(e.X, e.Y).Type == DataGridViewHitTestType.Cell)
                {
                    // 获取当前点击的行
                    DataGridViewRow row = dataGridView1.Rows[dataGridView1.HitTest(e.X, e.Y).RowIndex];
                    // 假设你的DataGridView有两列，
                    if (row.Cells["名称"] != null)
                    {
                        // 将数据从所选行的单元格显示到textBox1
                        textBox1.Text = row.Cells["名称"].Value.ToString();

                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show($"异常：{ex.Message}");
            }

        }
        private void uiTabControl1_Selecting(object sender, TabControlCancelEventArgs e)
        {
            if (uiTabControl1.SelectedIndex == 2)
            {
                if (cMainModel.cMainModel.setting.UserName != "开发者")
                {
                    MessageBox.Show(" 无权限！！！");
                    e.Cancel = true;
                }
            }
        }
        #region 自动删除运行Log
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
                    LogAuto.Notify($"以删除过期LOG：{dir.Path}！！！", LogName.删除LOG记录);

                }
                catch (Exception ex)
                {
                    MessageBox.Show("删除目录错误: " + dir.Path + ". Exception: " + ex.Message);
                }
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            try
            {
                cUserForm.setting.saveDays = textBox2.Text;

            }
            catch (Exception)
            {
                throw;
            }

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            //float[] x = new float[4];
            //float[] y = new float[4];
            //float[] z = new float[4];
            //x[0] = (float)cUserForm.setting.Up1_X;
            //x[1] = (float)cUserForm.setting.Up2_X;
            //x[2] = (float)cUserForm.setting.Up3_X;
            //x[3] = (float)cUserForm.setting.Up4_X;

            //y[0] = (float)cUserForm.setting.Up1_Y;
            //y[1] = (float)cUserForm.setting.Up2_Y;
            //y[2] = (float)cUserForm.setting.Up3_Y;
            //y[3] = (float)cUserForm.setting.Up4_Y;

            //z[0] = Convert.ToSingle(UP1_Z.Text);
            //z[1] = Convert.ToSingle(UP2_Z.Text);
            //z[2] = Convert.ToSingle(UP3_Z.Text);
            //z[3] = Convert.ToSingle(UP4_Z.Text);

            //Method.RaRb(x, y, z, out double Ra, out double Rb);
            //Ra = Ra - 90;

            //Rb = Rb - 90;
            //UPRa.Text = Ra.ToString("f4");
            //UPRb.Text = Rb.ToString("f4");









            if (Method.ReadUpLaser(out float[] x, out float[] y, out float[] z))
            {
                Method.RaRb(x, y, z, out double Ra, out double Rb);
                Ra = Ra - 90;
                Rb = 90 - Rb;
                int num = 0;
                if (cUserForm.setting.EnUp1) { UP1_Z.Text = z[num].ToString("f4"); num++; }
                if (cUserForm.setting.EnUp2) { UP2_Z.Text = z[num].ToString("f4"); num++; }
                if (cUserForm.setting.EnUp3) { UP3_Z.Text = z[num].ToString("f4"); num++; }
                if (cUserForm.setting.EnUp4) { UP4_Z.Text = z[num].ToString("f4"); num++; }
                UPRa.Text = Ra.ToString("f4");
                UPRb.Text = Rb.ToString("f4");
            }
            else
            {
                ShowErrorTip("运算出错，请检查激光数量是否少于3个！");
            }


        }






        private void button6_Click(object sender, EventArgs e)
        {
            if (Method.ReadDownLaser(out float[] x, out float[] y, out float[] z))
            {
                Method.RaRb(x, y, z, out double Ra, out double Rb);
                Ra = Ra - 90;
                Rb = 90 - Rb;
                int num = 0;
                if (cUserForm.setting.EnDown1) { Down1_Z.Text = z[num].ToString("f4"); num++; }
                if (cUserForm.setting.EnDown2) { Down2_Z.Text = z[num].ToString("f4"); num++; }
                if (cUserForm.setting.EnDown3) { Down3_Z.Text = z[num].ToString("f4"); num++; }
                if (cUserForm.setting.EnDown4) { Down4_Z.Text = z[num].ToString("f4"); num++; }
                DownRa.Text = Ra.ToString("f4");
                DownRb.Text = Rb.ToString("f4");
            }
            else
            {
                ShowErrorTip("运算出错，请检查激光数量是否少于3个！");
            }
        }

        private void ckb_UP1_CheckedChanged(object sender, EventArgs e)
        {
            cUserForm.setting.EnUp1 = ckb_UP1.Checked;
        }

        private void ckb_UP2_CheckedChanged(object sender, EventArgs e)
        {
            cUserForm.setting.EnUp2 = ckb_UP2.Checked;
        }

        private void ckb_UP3_CheckedChanged(object sender, EventArgs e)
        {
            cUserForm.setting.EnUp3 = ckb_UP3.Checked;
        }

        private void ckb_UP4_CheckedChanged(object sender, EventArgs e)
        {
            cUserForm.setting.EnUp4 = ckb_UP4.Checked;
        }

        private void ckb_Down1_CheckedChanged(object sender, EventArgs e)
        {
            cUserForm.setting.EnDown1 = ckb_Down1.Checked;
        }

        private void ckb_Down2_CheckedChanged(object sender, EventArgs e)
        {
            cUserForm.setting.EnDown2 = ckb_Down2.Checked;
        }

        private void ckb_Down3_CheckedChanged(object sender, EventArgs e)
        {
            cUserForm.setting.EnDown3 = ckb_Down3.Checked;
        }

        private void ckb_Down4_CheckedChanged(object sender, EventArgs e)
        {
            cUserForm.setting.EnDown4 = ckb_Down4.Checked;
        }

        private void UP1_X_TextChanged(object sender, EventArgs e)
        {
            try
            {
                cUserForm.setting.Up1_X = Convert.ToDouble(UP1_X.Text);
            }
            catch (Exception)
            {
            }

        }

        private void UP2_X_TextChanged(object sender, EventArgs e)
        {
            try
            {
                cUserForm.setting.Up2_X = Convert.ToDouble(UP2_X.Text);
            }
            catch (Exception)
            {
            }
        }

        private void UP3_X_TextChanged(object sender, EventArgs e)
        {
            try
            {
                cUserForm.setting.Up3_X = Convert.ToDouble(UP3_X.Text);
            }
            catch (Exception)
            {
            }
        }

        private void UP4_X_TextChanged(object sender, EventArgs e)
        {
            try
            {
                cUserForm.setting.Up4_X = Convert.ToDouble(UP4_X.Text);
            }
            catch (Exception)
            {
            }
        }

        private void Down1_X_TextChanged(object sender, EventArgs e)
        {
            try
            {
                cUserForm.setting.Down1_X = Convert.ToDouble(Down1_X.Text);
            }
            catch (Exception)
            {
            }
        }

        private void Down2_X_TextChanged(object sender, EventArgs e)
        {
            try
            {
                cUserForm.setting.Down2_X = Convert.ToDouble(Down2_X.Text);
            }
            catch (Exception)
            {
            }
        }

        private void Down3_X_TextChanged(object sender, EventArgs e)
        {
            try
            {
                cUserForm.setting.Down3_X = Convert.ToDouble(Down3_X.Text);
            }
            catch (Exception)
            {
            }
        }

        private void Down4_X_TextChanged(object sender, EventArgs e)
        {
            try
            {
                cUserForm.setting.Down4_X = Convert.ToDouble(Down4_X.Text);
            }
            catch (Exception)
            {
            }
        }

        private void UP1_Y_TextChanged(object sender, EventArgs e)
        {
            try
            {
                cUserForm.setting.Up1_Y = Convert.ToDouble(UP1_Y.Text);
            }
            catch (Exception)
            {
            }
        }

        private void UP2_Y_TextChanged(object sender, EventArgs e)
        {
            try
            {
                cUserForm.setting.Up2_Y = Convert.ToDouble(UP2_Y.Text);
            }
            catch (Exception)
            {
            }
        }

        private void UP3_Y_TextChanged(object sender, EventArgs e)
        {
            try
            {
                cUserForm.setting.Up3_Y = Convert.ToDouble(UP3_Y.Text);
            }
            catch (Exception)
            {
            }
        }

        private void UP4_Y_TextChanged(object sender, EventArgs e)
        {
            try
            {
                cUserForm.setting.Up4_Y = Convert.ToDouble(UP4_Y.Text);
            }
            catch (Exception)
            {
            }
        }

        private void Down1_Y_TextChanged(object sender, EventArgs e)
        {
            try
            {
                cUserForm.setting.Down1_Y = Convert.ToDouble(Down1_Y.Text);
            }
            catch (Exception)
            {
            }
        }

        private void Down2_Y_TextChanged(object sender, EventArgs e)
        {
            try
            {
                cUserForm.setting.Down2_Y = Convert.ToDouble(Down2_Y.Text);
            }
            catch (Exception)
            {
            }
        }

        private void Down3_Y_TextChanged(object sender, EventArgs e)
        {
            try
            {
                cUserForm.setting.Down3_Y = Convert.ToDouble(Down3_Y.Text);
            }
            catch (Exception)
            {
            }
        }

        private void Down4_Y_TextChanged(object sender, EventArgs e)
        {
            try
            {
                cUserForm.setting.Down4_Y = Convert.ToDouble(Down4_Y.Text);
            }
            catch (Exception)
            {
            }
        }

        private void label51_Click(object sender, EventArgs e)
        {

        }

        private void tabPage3_Click(object sender, EventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {
            Method.ResetUpLaser();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            Method.ResetDownLaser();
        }

        private void button9_Click(object sender, EventArgs e)
        {

            cUserForm.setting.StandardThickness = Convert.ToDouble(textBox5.Text);
            Method.ReadThicknessLaser(out float Up, out float Down);
            cUserForm.setting.UpLaserStandard = Math.Round(Up, 4);
            cUserForm.setting.DownLaserStandard = Math.Round(Down, 4);
            textBox3.Text = Up.ToString("f4");
            textBox4.Text = Down.ToString("f4");

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {
           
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
        #endregion

    }
}
