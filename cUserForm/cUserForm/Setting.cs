using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using cMainModel;
using ViewControl;

namespace cUserForm
{

    [Serializable]
    public class Setting
    {
        public int iVisionNum = 1;
        public string FlowBuildPath = "";

        [NonSerialized]
        public HalconView[] hWindowControls = new HalconView[10];

        /// <summary>
        /// 保存天数
        /// </summary>
        public string saveDays = "5";


        /// <summary>
        /// X基准位置坐标
        /// </summary>
        public double StandX;

        /// <summary>
        /// Y基准位置坐标
        /// </summary>
        public double StandY;


 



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
            cx_Formatter.JsonDAL.Write(cUserForm.setting, cMainModel.cMainModel.setting.SystemSettingFolder + "\\产品\\" + cMainModel.cMainModel.setting.ProductName + "\\cUserForm\\Setting.cx");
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
    /// <summary>
    /// 输出结果数据
    /// </summary>
    public class OutResultPar
    {
        public string 时间 { get; set; }

        public string Lens1相机1_X { get; set; }
        public string Lens1相机1_Y { get; set; }
        public string Lens1相机2_X { get; set; }
        public string Lens1相机2_Y { get; set; }
        public string Lens1相机3_X { get; set; }
        public string Lens1相机3_Y { get; set; }
        public string Lens2校正相机_X { get; set; }
        public string Lens2校正相机_Y { get; set; }
        public string Lens1预对位相机_X { get; set; }
        public string Lens1预对位相机_Y { get; set; }

        public string Lens1质心_X { get; set; }
        public string Lens1质心_Y { get; set; }

        public string Lens2质心_X { get; set; }
        public string Lens2质心_Y { get; set; }

    }

}
