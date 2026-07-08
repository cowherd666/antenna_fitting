using cMainModel;
using Sunny.UI;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace cUserForm
{

    public enum LogName 
    {

        相机1,
        相机2,
        删除LOG记录

    }
    public enum LogLevel 
    {
        Info,
    }
    public class LogAuto
    {
      
        public struct MessageInfo
        {
            public string Message { get; set; }
            public LogName LogName { get; set; }
            public LogLevel LogLevel { get; set; }
        }

        private static int[] messageCount = new int[11];
        private static ConcurrentQueue<MessageInfo> messageQueue;

        public static void Notify(string message, LogName logName, LogLevel logLevel = LogLevel.Info)
        {
            message = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss:fff}] [{logLevel}]:   {message}\r\n";
            messageQueue?.Enqueue(new MessageInfo() { Message = message, LogName = logName, LogLevel = logLevel });
        }

        public static void Init(List<UIRichTextBox> textBoxList)
        {
            if (messageQueue==null) 
            {
                messageQueue = new ConcurrentQueue<MessageInfo>();
            }
            Task.Run(() => 
            {
                while (true)
                {

                    try
                    {
                        if (messageQueue.TryDequeue(out MessageInfo messageInfo))
                        {
                            Setting.WriteLogTxt(messageInfo.Message, messageInfo.LogName);
                            if ((int)messageInfo.LogName <= textBoxList.Count)
                            {
                                textBoxList[(int)messageInfo.LogName].BeginInvoke( new Action<UIRichTextBox, MessageInfo>(ShowMessage),
                                textBoxList[(int)messageInfo.LogName], messageInfo).AsyncWaitHandle.WaitOne();
                            }
                        }
                        else Thread.Sleep(10);
                    }
                    catch
                    { 
                    }
                }
            });
        }

        private static void ShowMessage(UIRichTextBox txtShow, MessageInfo messageInfo)
        {
            try
            {
                if (messageInfo.LogLevel == LogLevel.Info)
                {
                    txtShow.AppendText(messageInfo.Message);
                }
                messageCount[(int)messageInfo.LogName]++;
                if (messageCount[(int)messageInfo.LogName] > 1000)
                {
                    string[] lines = txtShow.Lines;
                    List<string> a = lines.ToList();
                    a.RemoveRange(0, 500);
                    txtShow.Lines = a.ToArray();
                    messageCount[(int)messageInfo.LogName] = 500;
                }
                txtShow.ScrollToCaret();
            }
            catch { }
        }



       

    }

}
