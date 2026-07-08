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
using static System.Net.WebRequestMethods;
using Microsoft.SqlServer.Server;
using static cMainModel.Vision;
using System.Runtime.InteropServices;
using System.Diagnostics;

namespace cUserForm
{
    public class TurbowarpFlow
    {
        bool StartTurbowarpFlow = false;
        CommunicationBase Communication;
        ConcurrentQueue<string> queue;
        public string folderPath = @"D:\设备运行Log文件";

        public void Init(string Name)
        {


            cUserForm.form1.publicClass.DeleteAutomaticallyLog(folderPath, Convert.ToInt32(cUserForm.setting.saveDays));
            if (cUserForm.setting.FlowBuildPath != "" && cx_File.ExistsFile(cUserForm.setting.FlowBuildPath))
            {
                var a = Task.Run(() => {
                    Thread.Sleep(500);
                    cUserForm.form1.panel1.BeginInvoke(new Action(() => {
                        cUserForm.form1.uiTabControl1.SelectedIndex = 3;
                        cUserForm.form1.publicClass.startEXE(cUserForm.form1.panel1);
                        cUserForm.form1.uiTabControl1.SelectedIndex = 0;
                    }));
                });

            }



            MachineStatus.eventEstop += AutoStop;
            MachineStatus.eventStart += AutoStart;
            MachineStatus.eventStop += AutoPause;
            MachineStatus.eventGoHome += AutoGohome;
            MachineStatus.eventAutoManual += AutoStop;

            Communication = cMainModel.Setting.ListCommunicationBase[Name];

            queue = new ConcurrentQueue<string>();



            Thread thread = new Thread(new ThreadStart(CommuWorking));
            thread.Priority = ThreadPriority.Highest;
            thread.IsBackground = true;
            thread.Start();


            Thread thread1 = new Thread(new ThreadStart(WriteData));
            thread1.Priority = ThreadPriority.Highest;
            thread1.IsBackground = true;
            thread1.Start();

            Thread tAutoReset = new Thread(new ThreadStart(AutoReset));
            tAutoReset.IsBackground = true;
            tAutoReset.Start();

        }


        public void CommuWorking()
        {
            try
            {
                string CmdMore = "";
                LogAuto.Notify($"开始接受{Communication.Name}信息", LogName.相机1);
                while (!MachineStatus.bCloseing)
                {
                    if (Communication.bInitOK)
                    {

                        string hexString = Communication.Read();

                        hexString = hexString.Replace("\r", "");

                        string Cmd = CmdMore + hexString;
                        if (Cmd.IndexOf('\n') != -1)
                        {
                            hexString = Cmd.Substring(0, Cmd.IndexOf('\n'));
                            CmdMore = Cmd.Substring(Cmd.IndexOf('\n') + 1);
                        }
                        else
                        {
                            hexString = "";
                            CmdMore = Cmd;
                        }



                        if (hexString != "")
                        {
                            Task.Run(() =>
                            {
                                for (int i = 0; i < 1; i++)
                                {
                                    LogAuto.Notify($"收到{Communication.Name}信息：{hexString}", LogName.相机1);

                                    //通用指令
                                    string[] cmd = hexString.Split('/');//指令拆分

                                    //点位运动
                                    if (cmd.Length == 3 && cmd[0] == "点位运动")//例子："点位运动/取料模组/待机位置"
                                    {
                                        //cMotion.MotionP.Dic_PlatformConfiguration[cmd[1]].Runner.RunnerStop();
                                        //Thread.Sleep(10);
                                        cMotion.MotionP.Dic_PlatformConfiguration[cmd[1]].Runner.Jump(cmd[2], true, MachineStatus.bAuto);
                                        Send(hexString + "/完成");
                                        continue;
                                    }

                                    //直线插补
                                    if (cmd.Length == 4 && cmd[0] == "直线插补")//例子："直线插补/取料模组/待机位置/插补速度"
                                    {
                                        //cMotion.MotionP.Dic_PlatformConfiguration[cmd[1]].Runner.RunnerStop();
                                        //Thread.Sleep(10);


                                        AxisType axis1 = new AxisType(), axis2 = new AxisType();
                                        foreach (AxisType item in cMotion.MotionP.Dic_PlatformConfiguration[cmd[1]].Runner.Dic_RunnerAxis.Keys)
                                        {
                                            if (Enum.GetName(typeof(AxisType), item) == cMotion.MotionP.Dic_PlatformConfiguration[cmd[1]].Runner.Dic_Pos[cmd[2]]["插补轴1"])
                                            {
                                                axis1 = item;
                                            }
                                            if (Enum.GetName(typeof(AxisType), item) == cMotion.MotionP.Dic_PlatformConfiguration[cmd[1]].Runner.Dic_Pos[cmd[2]]["插补轴2"])
                                            {
                                                axis2 = item;
                                            }
                                        }

                                        cMainModel.AxisVel axisVel = cMotion.MotionP.Dic_PlatformConfiguration[cmd[1]].Runner.Dic_RunnerVel[cmd[3]][axis1];
                                        cMotion.MotionP.Dic_PlatformConfiguration[cmd[1]].Runner.LineMove(cmd[2], axis1, axis2, axisVel, true, MachineStatus.bAuto);
                                        Send(hexString + "/完成");
                                        continue;
                                    }
                                    //点位运动加视觉补偿
                                    if (cmd.Length == 6 && cmd[0] == "点位运动")//例子："点位运动/取料模组/取料位置/0/0/0"
                                    {
                                        //cMotion.MotionP.Dic_PlatformConfiguration[cmd[1]].Runner.RunnerStop();
                                        //Thread.Sleep(10);

                                        Dictionary<AxisType, double> DicOffsetValue1 = new Dictionary<AxisType, double>();
                                        DicOffsetValue1.Add(AxisType.X, Convert.ToDouble(cmd[3]));
                                        DicOffsetValue1.Add(AxisType.Y, Convert.ToDouble(cmd[4]));
                                        DicOffsetValue1.Add(AxisType.U, Convert.ToDouble(cmd[5]));
                                        cMotion.MotionP.Dic_PlatformConfiguration[cmd[1]].Runner.Jump(cmd[2], DicOffsetValue1, true, MachineStatus.bAuto);
                                        Send(hexString + "/完成");
                                        continue;
                                    }

                                    //速度设置
                                    if (cmd.Length == 3 && cmd[0] == "速度设置")//例子："速度设置/取料模组/运行速度"
                                    {
                                        cMotion.MotionP.Dic_PlatformConfiguration[cmd[1]].Runner.SetVel(cmd[2]);
                                        Send(hexString + "/完成");
                                        continue;
                                    }

                                    //单轴连续启停
                                    if (cmd.Length == 3 && cmd[0] == "单轴连续启停")//例子："单轴连续启停/取料X轴/正转"
                                    {
                                        cMotion.MotionP.Dic_Axis[cmd[1]].Stop();
                                        switch (cmd[2])
                                        {
                                            case "正转":
                                                cMotion.MotionP.Dic_Axis[cmd[1]].JOG(MotionDir.CW);
                                                break;
                                            case "反转":
                                                cMotion.MotionP.Dic_Axis[cmd[1]].JOG(MotionDir.CCW);
                                                break;
                                            case "停止":
                                                cMotion.MotionP.Dic_Axis[cmd[1]].Stop();
                                                break;
                                        }
                                        Send(hexString + "/完成");
                                        continue;
                                    }

                                    //单轴寸动
                                    if (cmd.Length == 3 && cmd[0] == "单轴寸动")//例子："单轴寸动/取料X轴/5"
                                    {
                                        try
                                        {
                                            cMotion.MotionP.Dic_Axis[cmd[1]].Stop();

                                            cMotion.MotionP.Dic_Axis[cmd[1]].RelMove(Convert.ToDouble(cmd[2]));
                                            Thread.Sleep(50);
                                            while (!cMotion.MotionP.Dic_Axis[cmd[1]].GetMoveDone())
                                            {
                                                Thread.Sleep(20);
                                                if (MachineStatus.bEstop || !MachineStatus.bCloseing)
                                                {
                                                    return;
                                                }
                                            }
                                            Send(hexString + "/完成");
                                        }
                                        catch (Exception)
                                        {

                                            Send(hexString + "/异常");
                                        }
                                        continue;
                                    }
                                    //单轴绝对运动
                                    if (cmd.Length == 3 && cmd[0] == "单轴绝对运动")//例子："单轴绝对运动/取料X轴/5"
                                    {
                                        try
                                        {
                                            cMotion.MotionP.Dic_Axis[cmd[1]].Stop();

                                            cMotion.MotionP.Dic_Axis[cmd[1]].AbsMove(Convert.ToDouble(cmd[2]));
                                            Thread.Sleep(50);
                                            while (!cMotion.MotionP.Dic_Axis[cmd[1]].GetMoveDone())
                                            {
                                                Thread.Sleep(20);
                                                if (MachineStatus.bEstop || !MachineStatus.bCloseing)
                                                {
                                                    return;
                                                }
                                            }
                                            Send(hexString + "/完成");
                                        }
                                        catch (Exception)
                                        {

                                            Send(hexString + "/异常");
                                        }
                                        continue;
                                    }

                                    //平台单轴回零
                                    if (cmd.Length == 4 && cmd[0] == "平台单轴回零")//例子：平台单轴回零/取料模组/取料X轴/回零速度"
                                    {
                                        try
                                        {
                                            cMotion.MotionP.Dic_Axis[cmd[2]].Stop();


                                            AxisType axisType = new AxisType();
                                            foreach (AxisType item in cMotion.MotionP.Dic_PlatformConfiguration[cmd[1]].Runner.Dic_RunnerAxis.Keys)
                                            {

                                                if (cMotion.MotionP.Dic_PlatformConfiguration[cmd[1]].Runner.Dic_RunnerAxis[item].Name == cmd[2])
                                                {
                                                    axisType = item;
                                                    break;
                                                }


                                            }
                                            AxisVel axisVel = cMotion.MotionP.Dic_PlatformConfiguration[cmd[1]].Runner.Dic_RunnerVel[cmd[3]][axisType];

                                            cMotion.MotionP.Dic_PlatformConfiguration[cmd[1]].Runner.GoHome(axisType, axisVel, true, false);

                                            Send(hexString + "/完成");
                                        }
                                        catch (Exception EX)
                                        {

                                            Send(hexString + "/异常");
                                        }
                                        continue;
                                    }

                                    //读取输入
                                    if (cmd.Length == 2 && cmd[0] == "读取输入")//例子："读取输入/左贴合真空检测"
                                    {
                                        try
                                        {
                                            if (cMotion.MotionP.Dic_IO_Input[cmd[1]].GetInput())
                                            {
                                                Send(hexString + "/ON");
                                            }
                                            else
                                            {
                                                Send(hexString + "/OFF");
                                            }
                                        }
                                        catch (Exception)
                                        {
                                            Send(hexString + "/异常");
                                        }
                                        continue;
                                    }

                                    //等待输入信号ON
                                    if (cmd.Length == 2 && cmd[0] == "等待输入信号ON")//例子："等待输入信号ON/左贴合真空检测"
                                    {
                                        try
                                        {
                                            WaitToON(cmd[1], true, false, 3, true);
                                            Send(hexString + "/完成");
                                        }
                                        catch (Exception)
                                        {
                                            Send(hexString + "/异常");
                                        }
                                        continue;
                                    }

                                    //等待输入信号OFF
                                    if (cmd.Length == 2 && cmd[0] == "等待输入信号OFF")//例子："等待输入信号OFF/左贴合真空检测"
                                    {
                                        try
                                        {
                                            WaitToOFF(cmd[1], true, false, 3, true);
                                            Send(hexString + "/完成");
                                        }
                                        catch (Exception)
                                        {
                                            Send(hexString + "/异常");
                                        }
                                        continue;
                                    }


                                    //读取输出
                                    if (cmd.Length == 2 && cmd[0] == "读取输出")//例子："读取输出/取料气缸初始位置电磁阀"
                                    {
                                        try
                                        {
                                            if (cMotion.MotionP.Dic_IO_Output[cmd[1]].GetOutput())
                                            {
                                                Send(hexString + "/ON");
                                            }
                                            else
                                            {
                                                Send(hexString + "/OFF");
                                            }
                                        }
                                        catch (Exception)
                                        {
                                            Send(hexString + "/异常");
                                        }
                                        continue;
                                    }

                                    //设置输出
                                    if (cmd.Length == 3 && cmd[0] == "设置输出")//例子："设置输出/取料气缸初始位置电磁阀/开"
                                    {
                                        try
                                        {
                                            cMotion.MotionP.Dic_IO_Output[cmd[1]].SetOutput(cmd[2] == "开" ? true : false);
                                            Send(hexString + "/完成");
                                        }
                                        catch (Exception)
                                        {
                                            Send(hexString + "/异常");
                                        }
                                        continue;
                                    }

                                    //气缸动作
                                    if (cmd.Length == 3 && cmd[0] == "气缸动作")//例子："气缸动作/取料气缸初始位置电磁阀/工作位"
                                    {
                                        try
                                        {
                                            CylinderRunner cylinderRunner = new CylinderRunner(cmd[1]);
                                            switch (cmd[2])
                                            {
                                                case "工作位":
                                                    //cMotion.MotionP.Dic_IO_Cylinder[cmd[1]].MoveToWrok();
                                                    cylinderRunner.MoveToWrok(false, true, MachineStatus.bAuto);
                                                    break;
                                                case "初始位":
                                                    //cMotion.MotionP.Dic_IO_Cylinder[cmd[1]].MoveToBase();
                                                    cylinderRunner.MoveToBase(false, true, MachineStatus.bAuto);
                                                    break;
                                            }

                                            Send(hexString + "/完成");
                                        }
                                        catch (Exception)
                                        {
                                            Send(hexString + "/异常");
                                        }
                                        continue;
                                    }


                                    //运行视觉任务
                                    if (cmd.Length == 2 && cmd[0] == "运行视觉任务")//例子："运行视觉任务/定位"
                                    {
                                        try
                                        {
                                            if (cMainModel.cMainModel.MainVision.RunVisionTask(cmd[1], cUserForm.setting.hWindowControls[0]))
                                            {
                                                Send(hexString + "/完成OK");
                                            }
                                            else
                                            {
                                                Send(hexString + "/完成NG");
                                            }
                                        }
                                        catch (Exception)
                                        {
                                            Send(cmd + "/异常");
                                        }
                                        continue;
                                    }
                                    //运行视觉任务
                                    if (cmd.Length == 3 && cmd[0] == "运行视觉任务")//例子："运行视觉任务/定位/1"
                                    {
                                        try
                                        {
                                            if (cMainModel.cMainModel.MainVision.RunVisionTask(cmd[1], cUserForm.setting.hWindowControls[Convert.ToInt32(cmd[2]) - 1]))
                                            {
                                                Send(hexString + "/完成OK");
                                            }
                                            else
                                            {
                                                Send(hexString + "/完成NG");
                                            }
                                        }
                                        catch (Exception)
                                        {
                                            Send(cmd + "/异常");
                                        }
                                        continue;
                                    }


                                    //获取视觉任务数据
                                    if (cmd.Length == 4 && cmd[0] == "获取视觉任务数据") //例子："获取视觉任务数据/上相机定位视觉任务/数据计算1/X"
                                    {
                                        try
                                        {
                                            if (cMainModel.cMainModel.MainVision.DicListVisionTask[cmd[1]].Find(s => s.ToolName == cmd[2]) != null)
                                            {
                                                double Data = cMainModel.cMainModel.MainVision.DicListVisionTask[cmd[1]].Find(s => s.ToolName == cmd[2]).VisionOutPut[cmd[3]];
                                                Send(hexString + "/完成OK/" + Data.ToString("f3"));

                                            }
                                            else
                                            {
                                                Send(hexString + "/完成NG");
                                            }
                                        }
                                        catch (Exception)
                                        {
                                            Send(cmd + "异常");
                                        }
                                        continue;
                                    }



                                    //报警
                                    if (cmd.Length == 4 && cmd[0] == "报警")//例子："报警/0/取料异常/2"    "报警/报警编号/取料异常/报警等级"
                                    {
                                        try
                                        {
                                            cMainModel.cMainModel.setting.Cx_Alarm.AddAlarm("前端" + cmd[1], cmd[2], "", Convert.ToInt32(cmd[3]));
                                            Send(hexString + "/完成");
                                        }
                                        catch (Exception)
                                        {
                                            Send(hexString + "/异常");
                                        }
                                        continue;
                                    }
                                    //读PLC地址数据16位整型
                                    if (cmd.Length == 2 && cmd[0] == "ModBus读16位整型")//例子："读16位整型/0"  
                                    {
                                        try
                                        {
                                            short data = cMainModel.Setting.ListCommunicationBase["PLC"].ReadShortData(Convert.ToUInt16(cmd[1]));
                                            Send(hexString + "/完成/" + data.ToString());
                                        }
                                        catch (Exception)
                                        {
                                            Send(hexString + "/异常/0");
                                        }
                                        continue;
                                    }
                                    //读PLC地址数据32位整型
                                    if (cmd.Length == 2 && cmd[0] == "ModBus读32位整型")//例子："读32位整型/0/"  
                                    {
                                        try
                                        {
                                            int data = cMainModel.Setting.ListCommunicationBase["PLC"].ReadIntData(Convert.ToUInt16(cmd[1]));
                                            Send(hexString + "/完成/" + data.ToString());
                                        }
                                        catch (Exception)
                                        {
                                            Send(hexString + "/异常/0");
                                        }
                                        continue;
                                    }
                                    //读PLC浮点数
                                    if (cmd.Length == 2 && cmd[0] == "ModBus读浮点型")//例子："读浮点数/0/"  
                                    {
                                        try
                                        {
                                            float data = cMainModel.Setting.ListCommunicationBase["PLC"].ReadFloatData(Convert.ToUInt16(cmd[1]));
                                            Send(hexString + "/完成/" + data.ToString());
                                        }
                                        catch (Exception)
                                        {
                                            Send(hexString + "/异常/0");
                                        }
                                        continue;
                                    }

                                    //写PLC地址数据16位整型
                                    if (cmd.Length == 3 && cmd[0] == "ModBus写16位整型")//例子："写16位整型/0/1"  
                                    {
                                        try
                                        {
                                            cMainModel.Setting.ListCommunicationBase["PLC"].WriteShortData(Convert.ToUInt16(cmd[1]), Convert.ToInt16(cmd[2]));
                                            Send(hexString + "/完成");
                                        }
                                        catch (Exception)
                                        {
                                            Send(hexString + "/异常");
                                        }
                                        continue;
                                    }
                                    //写PLC地址数据32位整型
                                    if (cmd.Length == 3 && cmd[0] == "ModBus写32位整型")//例子："写32位整型/0/1"  
                                    {
                                        try
                                        {
                                            cMainModel.Setting.ListCommunicationBase["PLC"].WriteIntData(Convert.ToUInt16(cmd[1]), Convert.ToInt32(cmd[2]));
                                            Send(hexString + "/完成");
                                        }
                                        catch (Exception)
                                        {
                                            Send(hexString + "/异常");
                                        }
                                        continue;
                                    }
                                    //写PLC浮点数
                                    if (cmd.Length == 3 && cmd[0] == "ModBus写浮点型")//例子："ModBus写浮点数/0/1"  
                                    {
                                        try
                                        {
                                            cMainModel.Setting.ListCommunicationBase["PLC"].WriteFloatData(Convert.ToUInt16(cmd[1]), Convert.ToSingle(cmd[2]));
                                            Send(hexString + "/完成");
                                        }
                                        catch (Exception)
                                        {
                                            Send(hexString + "/异常");
                                        }
                                        continue;
                                    }
                                    if (cmd.Length == 1 && cmd[0] == "设备回零完成")//例子："设备回零完成"  
                                    {
                                        MachineStatus.bHoming = false;
                                        MachineStatus.bHomeed = true;
                                        continue;
                                    }
                                }

                            });

                        }
                        else
                        {
                           
                        }

                    }
                    //Thread.Sleep(1);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"异常：{ex.Message}");
            }
        }



        /// <summary>
        /// 获取输入信号状态
        /// </summary>
        /// <param name="Name"></param>
        /// <returns></returns>
        public bool GetStatus(string Name)
        {
            bool res = false;
            try
            {
                res = cMotion.MotionP.Dic_IO_Input[Name].GetInput();
            }
            catch (Exception)
            {
            }
            return res;

        }


        /// <summary>
        /// 等待信号为ON
        /// </summary>
        /// <param name="WaitForever"></param>
        /// <param name="Alarm"></param>
        /// <param name="TimeOut"></param>
        /// <returns></returns>
        public bool WaitToON(string Name, bool bWaitForEver = true, bool bAlarm = true, double TimeOut = 3, bool AutoStutus = true)
        {
        Restart:
            if (AutoStutus)
            {
                while (GetPause())//判断设备当前状态，暂停的话则阻塞，等待启动后再执行
                {
                    Thread.Sleep(5);
                    if (GetStop())//设备切换成手动模式
                    {
                        break;
                    }
                }
                if (GetStop())//设备切换成手动模式
                {
                    return false;
                }
            }
            DateTime start = DateTime.Now;
        ReWait:
            if (GetStatus(Name))
            {
                return true;
            }
            else
            {
                if (DateTime.Now.Subtract(start).TotalSeconds > TimeOut)//超时
                {
                    if (bAlarm)
                    {
                        //输出报警
                        cMainModel.cMainModel.setting.Cx_Alarm.AddSystemAlarm("system", Name + "等待ON超时", "请检查IO状态是否正常！", 2);
                        if (bWaitForEver)
                        {
                            goto Restart;
                        }
                    }
                    if (bWaitForEver)
                    {
                        start = DateTime.Now;//重新计时
                        goto ReWait;
                    }
                    else
                    {
                        return false;
                    }
                }
                else
                {
                    Thread.Sleep(1);
                    goto ReWait;
                }
            }
        }


        /// <summary>
        /// 等待信号为OFF
        /// </summary>
        /// <param name="WaitForever"></param>
        /// <param name="Alarm"></param>
        /// <param name="TimeOut"></param>
        /// <returns></returns>
        public bool WaitToOFF(string Name, bool bWaitForEver = true, bool bAlarm = true, double TimeOut = 3, bool AutoStutus = true)
        {
        Restart:
            if (AutoStutus)
            {
                while (GetPause())//判断设备当前状态，暂停的话则阻塞，等待启动后再执行
                {
                    Thread.Sleep(5);
                    if (GetStop())//设备切换成手动模式
                    {
                        break;
                    }
                }
                if (GetStop())//设备切换成手动模式
                {
                    return false;
                }
            }
            DateTime start = DateTime.Now;
        ReWait:
            if (!GetStatus(Name))
            {
                return true;
            }
            else
            {
                if (DateTime.Now.Subtract(start).TotalSeconds > TimeOut)//超时
                {
                    if (bAlarm)
                    {
                        //输出报警
                        cMainModel.cMainModel.setting.Cx_Alarm.AddSystemAlarm("system", Name + "等待OFF超时", "请检查IO状态是否正常！", 2);
                        if (bWaitForEver)
                        {
                            goto Restart;
                        }

                    }
                    if (bWaitForEver)
                    {
                        start = DateTime.Now;//重新计时
                        goto ReWait;
                    }
                    else
                    {
                        return false;
                    }
                }
                else
                {
                    Thread.Sleep(1);
                    goto ReWait;
                }
            }
        }

        bool GetPause()
        {
            return !MachineStatus.bStart;
        }
        bool GetStop()
        {
            return !MachineStatus.bAuto;
        }
        void WriteData()
        {
            while (!MachineStatus.bCloseing)
            {
                Thread.Sleep(1);
                try
                {
                    if (queue.TryDequeue(out string Data))
                    {
                        Communication.Write(Data);
                        LogAuto.Notify($"发送给{Communication.Name}信息：{Data}", LogName.相机1);
                    }
                }
                catch (Exception ex)
                {


                }

            }
        }


        void Send(string Data)
        {
            queue.Enqueue(Data);
        }


        public bool AutoStop()
        {
            try
            {
                StartTurbowarpFlow = false;
                foreach (string item in cMotion.MotionP.Dic_PlatformConfiguration.Keys)
                {
                    cMotion.MotionP.Dic_PlatformConfiguration[item].Runner.bRunnerStop = true;
                    cMotion.MotionP.Dic_PlatformConfiguration[item].Runner.RunnerStop();
                }
                Send("设备停止");
                return true;
            }
            catch (Exception)
            {
                return false;
            }

        }
        public bool AutoStart()
        {
            if (MachineStatus.bAuto)
            {
                if (StartTurbowarpFlow == false)
                {
                    StartTurbowarpFlow = true;
                    //Send("设备启动");
                }
                else
                {
                    //Send("设备继续");
                }
            }
            return true;
        }
        public bool AutoPause()
        {
            //Send("设备暂停");
            return true;
        }
        public bool AutoGohome()
        {
            foreach (string item in cMotion.MotionP.Dic_PlatformConfiguration.Keys)
            {
                cMotion.MotionP.Dic_PlatformConfiguration[item].Runner.bRunnerStop = true;
                cMotion.MotionP.Dic_PlatformConfiguration[item].Runner.RunnerStop();
            }
            Send("设备停止");
            Thread.Sleep(1000);
            MachineStatus.bHomeed = false;
            MachineStatus.bHoming = true;
            Send("设备回零");
            return true;
        }
        /// <summary>
        /// 长按复位按钮设备回零
        /// </summary>
        void AutoReset()
        {
            try
            {
                while (!MachineStatus.bCloseing)
                {
                ReStart:
                    Thread.Sleep(20);
                    if (cMotion.MotionP.Dic_IO_SysInput["复位"].GetInput())
                    {
                        DateTime start = DateTime.Now;
                        while (cMotion.MotionP.Dic_IO_SysInput["复位"].GetInput())
                        {
                            Thread.Sleep(15);
                            if (DateTime.Now.Subtract(start).TotalSeconds > 2)
                            {
                                cUserForm.form1.ShowSuccessTip("长按超过2秒，松开按钮后开始自动回原点");
                                while (cMotion.MotionP.Dic_IO_SysInput["复位"].GetInput())
                                {
                                    Thread.Sleep(15);
                                    if (DateTime.Now.Subtract(start).TotalSeconds > 4)
                                    {
                                        cUserForm.form1.ShowSuccessTip("长按超过4秒，不执行回原点操作！");
                                        goto ReStart;
                                    }
                                }

                                AutoGohome();//开始回原点


                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MachineStatus.AddSystemLog(ex.Message);
                MessageBox.Show(ex.Message);
            }



        }

    }

    public class publicClass
    {

        public bool ShowPanle = true;


        // -------------------------- Win32 API声明 --------------------------


        [DllImport("user32.dll", SetLastError = true)]
        private static extern IntPtr GetDesktopWindow();

        [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Auto)]
        private static extern IntPtr SetWindowLong(IntPtr hWnd, int nIndex, IntPtr dwNewLong);

        [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Auto)]
        private static extern IntPtr GetWindowLong(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool SetForegroundWindow(IntPtr hWnd);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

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

        // -------------------------- 常量定义 --------------------------
        private const int GWL_STYLE = -16;     // 窗口普通样式索引
        private const int GWL_EXSTYLE = -20;   // 窗口扩展样式索引
        private const uint WS_CAPTION = 0x00C00000;   // 标题栏
        private const uint WS_THICKFRAME = 0x00040000;// 可调整大小的边框
        private const uint WS_MINIMIZEBOX = 0x00020000;// 最小化按钮
        private const uint WS_MAXIMIZEBOX = 0x00010000;// 最大化按钮
        private const uint WS_VISIBLE = 0x10000000;    // 窗口可见
        private const uint SWP_FRAMECHANGED = 0x0020;  // 强制刷新窗口非客户区（样式生效）
        private const uint SWP_SHOWWINDOW = 0x0040;    // 显示窗口
        private const int SW_RESTORE = 9;              // 恢复最小化的窗口

        // 窗口位置结构体
        [StructLayout(LayoutKind.Sequential)]
        private struct RECT
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
        }


        private static IntPtr m_OriginalWindowStyle;    // 原始普通样式
        private static IntPtr m_OriginalExStyle;        // 原始扩展样式
        private static Rectangle m_OriginalWindowRect;  // 原始位置大小



        public static bool UnembedProcess(Process appProcess)
        {
            if (appProcess == null || appProcess.HasExited || appProcess.MainWindowHandle == IntPtr.Zero)
                return false;

            IntPtr hWnd = appProcess.MainWindowHandle;
            const int GWL_STYLE = -16;
            const int GWL_EXSTYLE = -20;
            const uint SWP_FRAMECHANGED = 0x0020; // 强制刷新窗口非客户区
            const uint SWP_SHOWWINDOW = 0x0040;   // 显示窗口
            const int SW_RESTORE = 9;             // 恢复最小化窗口

            try
            {
                // 1. 先把父窗口改回桌面
                SetParent(hWnd, IntPtr.Zero);

                // 2. 还原原始普通样式
                SetWindowLong(hWnd, GWL_STYLE, m_OriginalWindowStyle);
                // 3. 还原原始扩展样式（如果嵌入时改过扩展样式一定要加这步）
                SetWindowLong(hWnd, GWL_EXSTYLE, m_OriginalExStyle);

                // 4. 强制刷新样式，让标题栏、边框、按钮立刻生效
                SetWindowPos(hWnd, IntPtr.Zero, 0, 0, 0, 0, SWP_FRAMECHANGED | SWP_SHOWWINDOW);

                // 5. 还原原始位置大小
                SetWindowPos(hWnd, IntPtr.Zero,
                    m_OriginalWindowRect.X,
                    m_OriginalWindowRect.Y,
                    m_OriginalWindowRect.Width,
                    m_OriginalWindowRect.Height,
                    SWP_SHOWWINDOW);

                // 6. 激活窗口
                ShowWindow(hWnd, SW_RESTORE);
                SetForegroundWindow(hWnd);

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"恢复失败：{ex.Message}");
                return false;
            }
        }







        //设置嵌入exe的常量
        private const int nIndex = -16;
        private const int dwNewLong = 0x10000000;
        public Process m_AppProcess;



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

                SaveOriginalWindowProperty(m_AppProcess);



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

        public void MoveWindow(System.Windows.Forms.Control parentControl)
        {
            if (ShowPanle && m_AppProcess!=null)
            {
                MoveWindow(m_AppProcess.MainWindowHandle, 0, 0, parentControl.Width, parentControl.Height, true);
            }
            
        }



        private void SaveOriginalWindowProperty(Process appProcess)
        {
            IntPtr hWnd = appProcess.MainWindowHandle;
            const int GWL_STYLE = -16;
            const int GWL_EXSTYLE = -20;

            // 保存原始普通样式
            m_OriginalWindowStyle = GetWindowLong(hWnd, GWL_STYLE);
            // 保存原始扩展样式
            m_OriginalExStyle = GetWindowLong(hWnd, GWL_EXSTYLE);
            // 保存原始位置大小
            GetWindowRect(hWnd, out RECT rect);
            m_OriginalWindowRect = new Rectangle(rect.Left, rect.Top, rect.Right - rect.Left, rect.Bottom - rect.Top);
        }

        public void startEXE(System.Windows.Forms.Control panel1)
        {
            int num = panel1.Controls.Count;
            ProcessStartInfo info = new ProcessStartInfo();
            info.FileName = cUserForm.setting.FlowBuildPath;
            info.UseShellExecute = false;
            info.CreateNoWindow = false;
            info.WindowStyle = ProcessWindowStyle.Minimized;
            m_AppProcess = Process.Start(info);

            ShowEXEToPanle(panel1);


                    


        }
        public void ShowEXEToPanle(System.Windows.Forms.Control panel1)
        {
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
        public void ShowHalconView(UITableLayoutPanel uiTableLayoutPanel1, string CCDName = "")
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
