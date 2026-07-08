using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using System.IO;
using cMainModel;

namespace 通讯库_TCP
{

    [Serializable]
    public class Setting
    {
        public bool Select { get; set; }//True：服务器   False：客户端
        public string IP { get; set; } = "192.168.3.10"; //IP地址
        public int Port { get; set; } = 8000;//端口号


        public bool EndStr { get; set; } = true;//回车符

        public bool EndStr2 { get; set; } = true;//换行符

        public bool Hex { get; set; } = true;//16进制接受
    }
}
