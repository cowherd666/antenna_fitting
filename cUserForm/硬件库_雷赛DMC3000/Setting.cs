using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using System.Windows.Forms;
using System.IO;
using cMainModel;
using System.Runtime.Serialization.Formatters.Binary;


namespace 硬件库_雷赛DMC3000
{
    [Serializable]
    public class Setting
    {
        public ushort ConnectNo=0;
        public ushort ConnectType=2;
        public string pconnectstring="192.168.5.11";
        public uint baud= 1000000;

    }


}
