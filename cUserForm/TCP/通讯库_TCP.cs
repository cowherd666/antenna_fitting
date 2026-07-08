using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using System.Net.Sockets;
using System.IO.Ports;
using System.Threading;
using cMainModel;
using Sunny.UI;
using System.Net;
using System.Collections;


namespace 通讯库_TCP
{
    [Serializable]
    public class 通讯库_TCP : CommunicationBase
    {

        [NonSerialized]
        FormSetting _frmSetting;

        [NonSerialized]
        public dynamic tcptx;
        [NonSerialized]
        public System.Timers.Timer t1 = new System.Timers.Timer(1000);

        public Setting setting;
        public override bool ShowSettingForm(UIPanel panel)
        {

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
        public override bool Close()
        {
            try
            {
                tcptx.close();
            }
            catch (Exception)
            {

            }
            return true;
        }
        public override bool Init(string name)
        {
            try
            {
                Name = name;

                if (setting == null)
                {
                    setting = new Setting();
                }
                t1 = new System.Timers.Timer(1000);
                t1.Elapsed += new System.Timers.ElapsedEventHandler(t1_Tick);
                t1.AutoReset = true;
                t1.Enabled = true;

                if (setting.Select)
                {
                    tcptx = new TCPHost();
                    if (tcptx.NewHost(setting.IP, setting.Port) == 0)
                    {
                        Console.WriteLine("等待连接");
                    }
                    else
                    {
                        Console.WriteLine("端口被占用");
                    }
                }
                else
                {
                    tcptx = new TCPClient();

                    tcptx.connect(setting.IP, setting.Port);
                }
                tcptx.HexRW = setting.Hex;

                bInitOK = tcptx.IsconnectSuccess;
                return bInitOK;


            }
            catch
            {
                bInitOK = false;
            }

            return bInitOK;

        }
        public override string Read()
        {
            string message = "";
            GetResponse(ref message);
            return message;
        }
        public override byte[] Readbyte()
        {
            byte[] Data = new byte[0];
            GetByteResponse(ref Data);
            return Data;
        }



        public override bool Write(string str)
        {
            try
            {
                if (tcptx.IsconnectSuccess)
                {
                    //tcptx.queue1.Clear();
                    if (setting.EndStr)
                    {
                        str = str + "\r";
                    }
                    if (setting.EndStr2)
                    {
                        str = str + "\n";
                    }

                    tcptx.Send(str);


                    //if (_frmSetting.Visible)
                    //{
                    //    _frmSetting.listBox1.BeginInvoke(new Action(() =>
                    //    {
                    //        if (_frmSetting.listBox1.Items.Count > 20)
                    //        {
                    //            _frmSetting.listBox1.Items.Clear();
                    //        }
                    //        _frmSetting.listBox1.Items.Add("PC>>Robot: " + Info);
                    //    }));
                    //}

                }
                return true;
            }
            catch (Exception)
            {

                return false;
            }

        }

        private void t1_Tick(object sender, System.Timers.ElapsedEventArgs e)
        {
            //bInitOK = Ser.IsconnectSuccess;
            bInitOK = tcptx.IsconnectSuccess;
        }


        public bool GetResponse(ref string Data)
        {
            try
            {
                string data;
                if (tcptx.IsconnectSuccess)
                {
                    if (tcptx.queue1.Count > 0)
                    {
                        data = tcptx.queue1.Dequeue().ToString();
                        Data = data;
                        //if (_frmSetting.Visible)
                        //{
                        //    _frmSetting.listBox1.BeginInvoke(new Action(() => { _frmSetting.listBox1.Items.Add("Robot>>PC: " + data); }));

                        //}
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
            catch (Exception)
            {

                return false;
            }

        }

        public bool GetByteResponse(ref byte[] Data)
        {

            try
            {
                byte[] data;
                if (tcptx.IsconnectSuccess)
                {
                    if (tcptx.queue1.Count > 0)
                    {
                        data = tcptx.queue1.Dequeue();
                        Data = data;
                        //if (_frmSetting.Visible)
                        //{
                        //    _frmSetting.listBox1.BeginInvoke(new Action(() => { _frmSetting.listBox1.Items.Add("Robot>>PC: " + data); }));

                        //}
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
            catch (Exception)
            {

                return false;
            }

        }

    }



    //服务端
    #region
    //TCPHost使用，首先先New一个新类，然后使用 NewHost函数开始侦听客户端，并自动接收数据;
    //需要发送数据时调用Send函数;
    //ReadCallback 函数会自动实时接收客户端发送过来的数据，需要做的数据处理，可以在此处做处理;
    #endregion
    public class TCPHost
    {
        public Queue queue1;
        public static object lock1 = new object();
        public Boolean IsconnectSuccess = false;
        public string HexString = "";
        public bool HexRW;
        Socket handler;

        //定义一个变量，用于标志socket是否主动关闭
        public bool closing;

        //定义TCP通讯IP地址及端口号；
        private string ServerIP = "192.168.1.1";
        private int ServerPort = 8000;
        //定义一个客户端连接后产生的Socket
        Socket handlertemp;
        //使用线程同步；
        private ManualResetEvent allDone = new ManualResetEvent(false);
        // 创建一个新的Socket
        Socket listener;
        //新建一个服务器通讯
        public int NewHost(string strIp, int iPort)
        {
            closing = false;
            int Result = 1;
            try
            {
                queue1 = new Queue();
                listener = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                ServerIP = strIp;
                ServerPort = iPort;
                IPAddress ipAddress = IPAddress.Parse(ServerIP);
                IPEndPoint localEndPoint = new IPEndPoint(ipAddress, ServerPort);
                listener.Bind(localEndPoint);
                Thread th = new Thread(new ThreadStart(BeginListen));
                th.IsBackground = true;
                th.Start();
                Result = 0;

            }
            catch
            {
                Result = 1;
            }
            return Result;
        }
        //
        private class StateObject
        {
            // Client  socket.
            public Socket workSocket = null;
            // Size of receive buffer.
            public const int BufferSize = 10240;
            // Receive buffer.
            public byte[] buffer = new byte[BufferSize];
            // Received data string.
            public StringBuilder sb = new StringBuilder();
        }
        //开始侦听端口，可同时侦听100个，即同一个IP地址和端口号可以与100个服务同时通讯，但需要客户端发送的信息带有标志性，否则无法判断哪个客户端对应哪个设备
        private void BeginListen()
        {
            try
            {
                listener.Listen(100);
                while (!closing)
                {
                    //设置线程等待状态
                    allDone.Reset();
                    //开始接收客户端连接
                    listener.BeginAccept(new AsyncCallback(AcceptCallback), listener);
                    // 此处等待线程同步，即等待 allDone.Set();
                    allDone.WaitOne();
                }
            }
            catch (Exception e)
            {
                IsconnectSuccess = false;
                Console.WriteLine(e.ToString());
            }
        }
        //开始等待客户端连接
        private void AcceptCallback(IAsyncResult ar)
        {
            if (closing == false)
            {
                try
                {
                    //不阻塞线程
                    allDone.Set();
                    // 等待客户端连接
                    Socket listener = (Socket)ar.AsyncState;
                    handler = listener.EndAccept(ar);
                    // Create the state object.
                    StateObject state = new StateObject();
                    state.workSocket = handler;
                    //handler.Send(Encoding.ASCII.GetBytes("@Connected Server!\r\n"));
                    handlertemp = handler;
                    IsconnectSuccess = true;
                    handler.BeginReceive(state.buffer, 0, StateObject.BufferSize, 0, new AsyncCallback(ReadCallback), state);
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.ToString());
                }
            }

        }
        //发送数据
        public int Send(string info)
        {
            int Result = 0;
            try
            {

                byte[] cmd;
                if (HexRW)
                {
                    cmd = HexStringToByteArray(info);
                }
                else
                {
                    cmd = Encoding.UTF8.GetBytes(info);
                }


                handlertemp.Send(cmd);

                //handlertemp.Send(System.Text.Encoding.Default.GetBytes(info));
            }
            catch
            {
                Result = 1;
            }
            return Result;

        }
        byte[] HexStringToByteArray(string hex)
        {
            string[] hexValues = hex.Split(' ');
            byte[] byteArray = new byte[hexValues.Length];

            for (int i = 0; i < hexValues.Length; i++)
            {
                byteArray[i] = Convert.ToByte(hexValues[i], 16);
            }

            return byteArray;
        }

        //接收数据
        private void ReadCallback(IAsyncResult ar)
        {
            if (closing == false)
            {
                //byte[] re = new byte[1024];
                String content = String.Empty;
                // Retrieve the state object and the handler socket
                // from the asynchronous state object.
                StateObject state = (StateObject)ar.AsyncState;
                handler = state.workSocket;

                try
                {
                    // Read data from the client socket.   
                    int bytesRead = handler.EndReceive(ar);
                    if (bytesRead > 0)
                    {
                        state.sb.Append(Encoding.UTF8.GetString(state.buffer, 0, bytesRead));
                        byte[] ss = new byte[bytesRead];
                        for (int i = 0; i < bytesRead; i++)
                        {
                            ss[i] = state.buffer[i];

                        }

                        content = state.sb.ToString();
                        HexString = "";
                        for (int i = 0; i < bytesRead; i++)
                        {
                            //HexString += (string.Format("{0:X0}", ss[i])) + " ";



                            if (i < bytesRead - 1)
                            {
                                HexString += (string.Format("{0:X0}", ss[i])) + " ";
                            }
                            else
                            {
                                HexString += (string.Format("{0:X0}", ss[i]));
                            }

                        }
                        //byte[] byteData = Encoding.Default.GetBytes(content);//.ASCII.GetBytes(content);

                        if (HexRW)
                        {
                            content = HexString;
                            lock (TCPHost.lock1)
                            {
                                queue1.Enqueue(ss);
                            }
                        }
                        else
                        {
                            lock (TCPHost.lock1)
                            {
                                queue1.Enqueue(content);
                            }
                        }



                        state.sb.Remove(0, state.sb.Length);
                        // Not all data received. Get more.
                        handler.BeginReceive(state.buffer, 0, StateObject.BufferSize, 0, new AsyncCallback(ReadCallback), state);

                    }
                    else
                    {
                        handler.Close();
                        IsconnectSuccess = false;
                    }

                }
                catch //(Exception e)
                {
                    handler.Close();
                    IsconnectSuccess = false;
                    //string ipstr = handler.RemoteEndPoint.ToString();
                    //ipstr = ipstr.Substring(0, ipstr.IndexOf(":"));
                    //for (int i = 0; i < 10; i++)
                    //{

                    //    if (globalUser.mysocket[i].IP == ipstr)
                    //    {
                    //        globalUser.mbNetIsConnect[i] = false;
                    //        globalUser.m_QNetInfo.Enqueue("接收" + globalUser.mbHostName[i] + "异常！");
                    //        break;
                    //    }
                    //}
                    //  globalUser.m_sNetInfo = "网络接收异常！";
                }
            }
            else
            {
                handler.Close();
                IsconnectSuccess = false;
            }


        }
        //关闭通讯
        public void close()
        {
            closing = true;
            allDone.Set();
            if (listener != null)
            {

                try
                {
                    //listener.Shutdown(SocketShutdown.Both);
                    handler.Shutdown(SocketShutdown.Both);
                }
                catch
                {

                }
                try
                {
                    //handler.Close();
                    listener.Close();
                }
                catch
                {

                }


            }


        }
    }

    //客户端
    #region
    //connect函数用于连接服务器
    //send函数用于发送数据
    //close函数用于关闭
    //IsconnectSuccess为Socket连接状态
    //Connettimeout为设置连接超时时间，此时间是个大概值，不为准确值
    //ConnetTimeOut为超时状态
    #endregion
    public class TCPClient
    {

        //异步连接情况，由异步连接回调函数置位
        public bool IsconnectSuccess = false;
        //定义一个字符串，用于记录连接错误信息
        public string SockErrorStr;
        //定义各一个变量，用于标志是否连接超时了
        public bool ConnetTimeOut;
        //设置连接超时设置，-1则表示没有超时，一直等待到连接成功
        public int Connettimeout = -1;
        public bool HexRW;
        public string HexString = "";
        private Socket theSocket;

        public Queue queue1 = new Queue();
        public static object lock1 = new object();


        //定义远程主机IP地址及端口号
        private string HostIP = "192.168.1.1";
        private int HostPort = 8000;
        //定义接收缓冲区大小
        private byte[] buffer = new byte[10240];
        //定义一个变量，用于标志socket是否主动关闭
        public bool closing;


        //设置IP地址及端口号
        public void connect(string strIp, int iPort)
        {

            HostIP = strIp;
            HostPort = iPort;
            closing = false;
            ConnetTimeOut = false;


            Thread con = new Thread(new ThreadStart(socket_create_connect));
            con.IsBackground = true;
            con.Start();
            //socket_create_connect(Connettimeout);
        }
        //开始连接服务器
        private void socket_create_connect()
        {
            try
            {
                IPAddress ipAddress = IPAddress.Parse(HostIP);
                IPEndPoint remoteEP = new IPEndPoint(ipAddress, HostPort);
                theSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                theSocket.SendTimeout = 1000;
                int connetnum = 0;
                theSocket.Blocking = true;


            reconnet:

                try
                {
                    theSocket.Connect(ipAddress, HostPort);
                    IsconnectSuccess = true;
                    StartKeepAlive();
                }
                catch
                {
                    if (Connettimeout < 0)
                    {
                        connetnum = -2;
                    }
                    else
                    {
                        connetnum++;
                    }

                    Thread.Sleep(100);

                }
                if (closing == false)
                {
                    if (IsconnectSuccess == false && connetnum < Connettimeout)
                    {
                        goto reconnet;
                    }
                    else if (IsconnectSuccess == true)
                    {
                        connetnum = 0;
                    }
                    else
                    {
                        ConnetTimeOut = true;
                        IsconnectSuccess = false;
                    }
                }

            }
            catch (Exception)
            {

            }

        }
        //重新连接
        private void Reconnet()
        {
            theSocket.Close();
            IsconnectSuccess = false;
            socket_create_connect();
        }
        //开始异步接收服务器数据
        private void StartKeepAlive()
        {
            theSocket.BeginReceive(buffer, 0, buffer.Length, SocketFlags.None, new AsyncCallback(OnReceiveCallback), theSocket);
        }
        //异步接收调用函数
        private void OnReceiveCallback(IAsyncResult ar)
        {
            if (closing == false)
            {
                Socket peerSock = (Socket)ar.AsyncState;
                try
                {

                    int BytesRead = peerSock.EndReceive(ar);
                    if (BytesRead > 0)
                    {
                        byte[] tmp = new byte[BytesRead];
                        Array.ConstrainedCopy(buffer, 0, tmp, 0, BytesRead);

                        HexString = "";
                        for (int i = 0; i < BytesRead; i++)
                        {
                            if (i < BytesRead - 1)
                            {
                                HexString += (string.Format("{0:X0}", tmp[i])) + " ";
                            }
                            else
                            {
                                HexString += (string.Format("{0:X0}", tmp[i])) ;
                            }
                            
                        

                        }

                        string abc = Encoding.Default.GetString(buffer, 0, BytesRead);///////do swich event

                        if (HexRW)
                        {
                            abc = HexString;
                        }

                        //需要做的数据处理，可以在此处做数据处理
                        lock (TCPClient.lock1)
                        {
                            queue1.Enqueue(abc);
                        }
                    }
                    else//对端gracefully关闭一个连接
                    {
                        //if (theSocket.Connected)//上次socket的状态
                        //{
                        IsconnectSuccess = false;
                        peerSock.Close();
                        Reconnet();
                        return;

                        //}
                    }
                    //此处buffer似乎要清空--待实现 zq

                    theSocket.BeginReceive(buffer, 0, buffer.Length, SocketFlags.None, new AsyncCallback(OnReceiveCallback), theSocket);
                }
                catch (Exception ex)
                {
                    //Keepalive检测网线断开引发的异常在这里捕获
                    if (closing == true)
                    {
                        peerSock.Close();
                        theSocket.Close();
                        return;
                    }

                    SockErrorStr = ex.ToString();
                    IsconnectSuccess = false;
                    Reconnet();
                    return;

                }
            }

        }
        //发送数据
        public int Send(string dataStr)
        {
            int result = 1;
            if (dataStr == null || dataStr.Length < 0)
                return result;
            try
            {



                // 需要发送的数据（十六进制格式）
                //string hexData = "48 65 6C 6C 6F 20 57 6F 72 6C 64";  // "Hello World" 的十六进制表示

                // 将十六进制字符串转换为字节数组
                byte[] cmd;
                if (HexRW)
                {
                     cmd = HexStringToByteArray(dataStr);
                }
                else
                {
                    cmd = Encoding.UTF8.GetBytes(dataStr);
                }
                





                //byte[] cmd = Encoding.Default.GetBytes(dataStr);

                int n = theSocket.Send(cmd);
                if (n < 1)
                {
                    result = 1;
                }
                else
                {
                    result = 0;
                }
            }
            catch (Exception ee)
            {
                SockErrorStr = ee.ToString();
                result = 1;
            }
            return result;
        }


         byte[] HexStringToByteArray(string hex)
        {
            string[] hexValues = hex.Split(' ');
            byte[] byteArray = new byte[hexValues.Length];

            for (int i = 0; i < hexValues.Length; i++)
            {
                byteArray[i] = Convert.ToByte(hexValues[i], 16);
            }

            return byteArray;
        }


        //关闭Socket,释放资源
        public void close()
        {
            try
            {
                closing = true;
                IsconnectSuccess = false;


                if (theSocket != null)
                {
                    if (theSocket.Connected)
                    {
                        try
                        {
                            theSocket.Shutdown(SocketShutdown.Both);
                        }
                        catch
                        {

                        }
                        try
                        {
                            theSocket.Close();
                        }
                        catch
                        {

                        }

                    }
                }



            }
            catch
            {

            }


        }


    }

}
