using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using cMainModel;
using static cUserForm.Ini;

namespace cUserForm
{

    [Serializable]
    public class Setting
    {
        public bool EnUp1, EnUp2, EnUp3, EnUp4;
        public double Up1_X, Up1_Y;
        public double Up2_X, Up2_Y;
        public double Up3_X, Up3_Y;
        public double Up4_X, Up4_Y;


        public bool EnDown1, EnDown2, EnDown3, EnDown4;
        public double Down1_X, Down1_Y;
        public double Down2_X, Down2_Y;
        public double Down3_X, Down3_Y;
        public double Down4_X, Down4_Y;

        /// <summary>
        /// 标准块的厚度
        /// </summary>
        public double StandardThickness;

        /// <summary>
        /// 校准时上激光的数值
        /// </summary>
        public double UpLaserStandard;

        /// <summary>
        /// 校准时下激光的数值
        /// </summary>
        public double DownLaserStandard;






        /// <summary>
        /// 保存天数
        /// </summary>
        public string saveDays = "";

        public Dictionary<string, Par> DicPar;
        public Setting()
        {
            if (DicPar == null)
            {
                DicPar = new Dictionary<string, Par>();
            }
            #region 手动添加
            //Par par1 = new Par();
            //par1.Name = "触发视觉拍照";
            //par1.Address = 0;
            //par1.Value = 1;
            //if (!DicPar.ContainsKey(par1.Name))
            //{
            //    DicPar.Add(par1.Name, par1);
            //}


            //Par par2 = new Par();
            //par2.Name = "移动对位X";
            //par2.Address = 0;
            //if (!DicPar.ContainsKey(par2.Name))
            //{
            //    DicPar.Add(par2.Name, par2);
            //}
            #endregion


        }

        /// <summary>
        /// 加载用户参数
        /// </summary>
        /// <returns></returns>
        public Setting Load()
        {
            Setting setting = (Setting)cx_Formatter.JsonDAL.Read<Setting>(cMainModel.cMainModel.setting.SystemSettingFolder + "\\产品\\" + cMainModel.cMainModel.setting.ProductName + "\\cUserForm\\Setting.cx");
            if (setting == null)
            {
                setting = new Setting();
            }
            return setting;
        }
        /// <summary>
        /// 保存用户参数
        /// </summary>
        /// <returns></returns>
        public bool Save()
        {
            cx_Formatter.JsonDAL.Write(this, cMainModel.cMainModel.setting.SystemSettingFolder + "\\产品\\" + cMainModel.cMainModel.setting.ProductName + "\\cUserForm\\Setting.cx");
            return true;
        }

        /// <summary>
        /// 写入TxtLog日志
        /// </summary>
        /// <param name="writedata"></param>
        /// <param name="name"></param>
        public static void WriteLogTxt(string writedata, LogName name)
        {
            try
            {
                string DirectoryName = $"D:\\设备参数\\运行Log文件\\{DateTime.Now.ToString("yyy-MM-dd")}";
                string FileName = $"D:\\设备参数\\运行Log文件\\{DateTime.Now.ToString("yyy-MM-dd")}\\{name}.txt";
                if (!Directory.Exists(DirectoryName)) 
                {
                    Directory.CreateDirectory(DirectoryName);
                }
                StreamWriter sw = File.Exists(FileName) ? File.AppendText(FileName) : File.CreateText(FileName);
                sw.WriteLine($"{writedata}\r\n");
                sw.Flush();
                sw.Close();
            }
            catch (Exception ex) 
            {
                MessageBox.Show($"写入Log异常{ex.Message}");
            }
        }

    }

    [Serializable]
    public class Par
    {
        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 地址
        /// </summary>
        public int Address { get; set; }
        /// <summary>
        /// 数值
        /// </summary>
        public dynamic Value { get; set; }

    }

    public class Num 
    {
        private int dispenseNumOK = int.Parse(IniHelper.DispenseNum.GetValue("Form1", "DispenseNumOK", "0"));
        /// <summary>
        /// 点胶OK数量
        /// </summary>
        public int DispenseNumOK
        {
            get { return dispenseNumOK; }
            set
            {
                dispenseNumOK = value;
                IniHelper.DispenseNum.SetValue("Form1", "DispenseNumOK", dispenseNumOK.ToString());
            }
        }


        private int dispenseNumNG = int.Parse(IniHelper.DispenseNum.GetValue("Form1", "DispenseNumNG", "0"));
        /// <summary>
        /// 点胶NG数量
        /// </summary>
        public int DispenseNumNG
        {
            get { return dispenseNumNG; }
            set
            {
                dispenseNumNG = value;
                IniHelper.DispenseNum.SetValue("Form1", "DispenseNumNG", dispenseNumNG.ToString());
            }
        }

    }


}
