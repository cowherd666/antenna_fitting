using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Sunny;

namespace 通讯库_TCP
{
    public partial class FormSetting : Sunny.UI.UIPage
    {
        通讯库_TCP Tcp;
        public FormSetting()
        {
            InitializeComponent();
        }
        public FormSetting(通讯库_TCP temp)
        {
            Tcp = temp;
            InitializeComponent();
        }
        private void FormSetting_Load(object sender, EventArgs e)
        {
            try
            {
                uiRadioButton1.Checked = Tcp.setting.Select;
                uiRadioButton2.Checked = !Tcp.setting.Select;
                uiTextBox2.Text = Tcp.setting.IP;
                uiTextBox3.Text = Tcp.setting.Port.ToString();
                uiCheckBox1.Checked = Tcp.setting.EndStr;
                uiCheckBox2.Checked = Tcp.setting.Hex;
                uiCheckBox3.Checked = Tcp.setting.EndStr2;
                timer1.Interval = 100;
                timer1.Start();
            }
            catch
            {

            }
            

        }
















        private void FormSetting_Initialize(object sender, EventArgs e)
        {

        }

        private void uiTableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void uiRadioButton1_CheckedChanged(object sender, EventArgs e)
        {
            
            if (uiRadioButton1.Checked)
            {
                uiRadioButton2.Checked = false;
            }
            Tcp.setting.Select = uiRadioButton1.Checked;
        }

        private void uiRadioButton2_CheckedChanged(object sender, EventArgs e)
        {
            if (uiRadioButton2.Checked)
            {
                uiRadioButton1.Checked = false;
            }
            Tcp.setting.Select = !uiRadioButton2.Checked;
        }

        private void uiTextBox2_TextChanged(object sender, EventArgs e)
        {
            try
            {
                Tcp.setting.IP = uiTextBox2.Text;

            }
            catch (Exception)
            {

             
            }
        }

        private void uiTextBox3_TextChanged(object sender, EventArgs e)
        {
            try
            {
                Tcp.setting.Port = Convert.ToInt32(uiTextBox3.Text);

            }
            catch (Exception)
            {


            }
        }

        private void uiButton1_Click(object sender, EventArgs e)
        {
            uiListBox1.BeginInvoke(new Action(() => { uiListBox1.Items.Add("PC >>: " + uiTextBox1.Text); }));
            Tcp.Write(uiTextBox1.Text);

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (Tcp.bInitOK)
            {
                if (this.Visible)
                {
                    string data = "";
                    if (Tcp.GetResponse(ref data))
                    {
                        uiListBox1.BeginInvoke(new Action(() => { uiListBox1.Items.Add(">> PC: " + data); }));
                    }
                }
            }
        }

        private void uiTableLayoutPanel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void uiCheckBox1_CheckedChanged(object sender, EventArgs e)
        {
            Tcp.setting.EndStr = uiCheckBox1.Checked;
        }

        private void uiCheckBox2_CheckedChanged(object sender, EventArgs e)
        {
            Tcp.setting.Hex = uiCheckBox2.Checked;
            Tcp.tcptx.HexRW = Tcp.setting.Hex;
        }

        private void uiListBox1_ItemClick(object sender, EventArgs e)
        {

        }

        private void uiCheckBox3_CheckedChanged(object sender, EventArgs e)
        {
            Tcp.setting.EndStr2 = uiCheckBox3.Checked;
        }
    }
}
