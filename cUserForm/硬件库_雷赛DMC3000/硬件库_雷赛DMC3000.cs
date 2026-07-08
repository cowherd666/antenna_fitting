using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Threading;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using Sunny.UI;
using cMainModel;
using csLTDMC;

namespace 硬件库_雷赛DMC3000
{
    [Serializable]
    public class 硬件库_雷赛DMC3000 : HardWareBase, Input, Output, iMotion
    {

        [NonSerialized]
        FormSetting _frmSetting;

        public Setting setting;//卡配置信息

        public string Name { get; set; }
        public int VelRatio { get; set; }

        [NonSerialized]
        public string Info;

        //显示窗口
        public override bool ShowSettingForm(UIPanel panel)
        {
            foreach (Control controlItem in panel.Controls)
            {
                controlItem.Visible = false;
            }
            panel.Controls.Clear();
            if (_frmSetting == null)
            {
                FormSetting frmSetting = new FormSetting(this);
                _frmSetting = frmSetting;
            }

            _frmSetting.TopLevel = false;
            _frmSetting.Size = panel.Size;
            _frmSetting.FormBorderStyle = FormBorderStyle.None;
            panel.Controls.Add(_frmSetting);
            _frmSetting.Show();

            return true;
        }
        //初始化
        public override bool Init(string name)
        {

            if (setting == null)
            {
                setting = new Setting();
            }
            hardwareName = name;
            bInitOK = true;


            if (!Init())
            {
                bInitOK = false;
            }

            return bInitOK;

        }

        public override bool Close()
        {
            bInitOK = false;

            LTDMC.dmc_board_init();
            LTDMC.dmc_board_close();
            return true;
        }


        public bool Init()
        {
            bool bInitOK1 = true;
            if (LTDMC.dmc_board_init()!=1)
            {
                Info = Info + "初始化卡失败!;";
                bInitOK1 = false;
            }
            else
            {

            }

            return bInitOK1;
        }




        public bool GetInput(int iChanal)
        {
            if (bInitOK)
            {
                if (LTDMC.dmc_read_inbit(setting.ConnectNo, (ushort)iChanal) == 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }


                
            }
            else
            {
                return false;
            }

        }

        public bool GetOutPut(int iChanal)
        {
            if (bInitOK)
            {
                if (LTDMC.dmc_read_outbit(setting.ConnectNo, (ushort)iChanal) == 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;
            }
        }

        public bool SetOutPut(int iChanal, bool bOn)
        {
            if (!bInitOK)
            {
                return false;
            }
            LTDMC.dmc_write_outbit(setting.ConnectNo, (ushort)iChanal, bOn == true ? (ushort)0 : (ushort)1);

            return true;



        }

        public bool GetMoveDone(int iAxis)
        {
            if (!bInitOK)
            {
                return false;
            }
            if (LTDMC.dmc_check_done(setting.ConnectNo, (ushort)iAxis) == 1)
            {
                return true;
            }
            else
            {
                return false;
            }

        }

        public bool GetHomeDone(int iAxis)
        {
            if (!bInitOK)
            {
                return false;
            }
            if (LTDMC.dmc_check_done(setting.ConnectNo, (ushort)iAxis) == 1)
            {
                return true;
            }
            else
            {
                return false;
            }

        }

        public bool GetCWL(int iAxis)
        {
            if (!bInitOK)
            {
                return false;
            }
            uint status = LTDMC.dmc_axis_io_status(setting.ConnectNo, (ushort)iAxis);
            
            return ((status & 0x02) > 0) ? true : false;
        }

        public bool GetAlarm(int iAxis)
        {
            if (!bInitOK)
            {
                return false;
            }
            uint status = LTDMC.dmc_axis_io_status(setting.ConnectNo, (ushort)iAxis);

            return ((status & 0x01) > 0) ? true : false;
        }

        public bool GetCCWL(int iAxis)
        {
            if (!bInitOK)
            {
                return false;
            }
            uint status = LTDMC.dmc_axis_io_status(setting.ConnectNo, (ushort)iAxis);

            return ((status & 0x04) > 0) ? true : false;
        }

        public bool GetHome(int iAxis)
        {
            if (!bInitOK)
            {
                return false;
            }
            uint status = LTDMC.dmc_axis_io_status(setting.ConnectNo, (ushort)iAxis);

            return ((status & 0x10) > 0) ? true : false;
        }

        public double GetActualPos(int iAxis)
        {
            if (!bInitOK)
            {
                return 0;
            }
            double pos = 0;
            pos =LTDMC.dmc_get_encoder(setting.ConnectNo, (ushort)iAxis );
            return pos;
        }

        public double GetCommandPos(int iAxis)
        {
            if (!bInitOK)
            {
                return 0;
            }
            double Pos = 0;
            Pos =LTDMC.dmc_get_position(setting.ConnectNo, (ushort)iAxis);
           
            return Pos;
        }

        public bool SetPos(int iAxis, double iPos)
        {
            if (!bInitOK)
            {
                return false;
            }
            LTDMC.dmc_set_position(setting.ConnectNo, (ushort)iAxis, (int)iPos);
            return true;
        }

        public bool Jog(int iAxis, MotionDir dir)
        {
            if (!bInitOK)
            {
                return false;
            }
            LTDMC .dmc_vmove (setting.ConnectNo, (ushort)iAxis, dir == MotionDir.CW ? (ushort)1 : (ushort)0);

            return true;
        }

        public bool AbsMoveSigle(int iAxis, double iPos)
        {
            if (!bInitOK)
            {
                return false;
            }
            LTDMC.dmc_pmove(setting.ConnectNo, (ushort)iAxis, (int)iPos, 1);
            return true;
        }

        public bool RelMoveSigle(int iAxis, double iPos)
        {
            if (!bInitOK)
            {
                return false;
            }
            LTDMC.dmc_pmove(setting.ConnectNo, (ushort)iAxis, (int)iPos, 0);
            return true;
        }

        public bool Home(int iAxis, AxisVel speed, int homeMode)
        {
            if (!bInitOK)
            {
                return false;
            }
            ushort home_mode = (ushort)homeMode;
            double low_vel = speed.StartSpeed;
            double High_Vel = speed.RunSpeed;
            double Tacc = speed.AccTime;
            double Tdec = speed.DecTime;
            double offsetpos = 0;


            LTDMC.dmc_set_homemode(setting.ConnectNo, (ushort)iAxis, 0, 0, home_mode, 0);
            LTDMC.dmc_set_home_position_unit(setting.ConnectNo, (ushort)iAxis, 1,0);
            LTDMC.dmc_home_move(setting.ConnectNo, (ushort)iAxis);

            return true;
        }

        public bool Stop(int iAxis)
        {
            if (!bInitOK)
            {
                return false;
            }
            LTDMC.dmc_stop(setting.ConnectNo, (ushort)iAxis, 1);
            return true;
        }

        public bool StopALL()
        {
            if (!bInitOK)
            {
                return false;
            }
            for (int i = 0; i < 8; i++)
            {
                LTDMC.dmc_stop(setting.ConnectNo, (ushort)i, 1);
            }

            

            return true;
        }

        public double GetEncPos(int iAxis)
        {
            if (!bInitOK)
            {
                return 0;
            }

            return LTDMC.dmc_get_encoder(setting.ConnectNo, (ushort)iAxis); 
        }

        public bool SetEncPos(int iAxis, int ipos)
        {
            if (!bInitOK)
            {
                return false;
            }
            LTDMC.dmc_set_encoder(setting.ConnectNo, (ushort)iAxis, ipos);

            return true;
        }

        public bool Servos(int iAxis, bool Switch)
        {
            if (!bInitOK)
            {
                return false;
            }
            if (Switch)
            {

                LTDMC.dmc_set_sevon_enable(setting.ConnectNo, (ushort)iAxis, 1);
            }
            else
            {
                LTDMC.dmc_set_sevon_enable(setting.ConnectNo, (ushort)iAxis, 0);
            }

            return true;
        }

        public bool GetServosSts(int iAxis)
        {
            if (!bInitOK)
            {
                return false;
            }
            if (LTDMC.dmc_read_sevon_pin(setting.ConnectNo, (ushort)iAxis) == 0)
            {

                return true;
            }
            else
            {
                return false;
            }
        }

        public bool SetSpd(int iAxis, AxisVel speed)
        {
            if (!bInitOK)
            {
                return false;
            }

            LTDMC.dmc_set_profile_unit(setting.ConnectNo, (ushort)iAxis, speed.StartSpeed, speed.RunSpeed, speed.AccTime, speed.DecTime, speed.RunSpeed);
            
            return true;
        }
    }



}
