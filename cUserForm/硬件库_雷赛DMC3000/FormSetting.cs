using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using Sunny;
using cMainModel;



namespace 硬件库_雷赛DMC3000
{
    public partial class FormSetting : Sunny.UI.UIPage
    {
        硬件库_雷赛DMC3000 motion;
        public FormSetting(硬件库_雷赛DMC3000 temp)
        {
            motion = temp;
            InitializeComponent();
        }
        private void FormSetting_Load(object sender, EventArgs e)
        {

            uiComboBox1.Text = motion.setting.ConnectNo.ToString();
            uiComboBox3.SelectedIndex = 0;
            toolStripStatusLabel1.Text = toolStripStatusLabel1.Text + motion.Info;
            timer1.Interval = 200;
            timer1.Start();

        }

        private void FormSetting_Initialize(object sender, EventArgs e)
        {

        }

        private void halconView1_Load(object sender, EventArgs e)
        {

        }

        private void uiTextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void uiCheckBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void uiTextBox7_TextChanged(object sender, EventArgs e)
        {


        }

        private void uiTextBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void uiTextBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void uiTextBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void uiTextBox5_TextChanged(object sender, EventArgs e)
        { 
        }

        private void uiTextBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void uiCheckBox2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void uiButton1_Click(object sender, EventArgs e)
        {

           
           
        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void uiTableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void uiLedBulb32_Click(object sender, EventArgs e)
        {

        }

        private void uiLabel7_Click(object sender, EventArgs e)
        {

        }

        private void uiComboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                Sunny.UI.UILabel[] labInputs = new Sunny.UI.UILabel[16] { labInput_1, labInput_2, labInput_3, labInput_4, labInput_5, labInput_6, labInput_7, labInput_8, labInput_9, labInput_10, labInput_11, labInput_12, labInput_13, labInput_14, labInput_15, labInput_16 };
                Sunny.UI.UILabel[] labOutputs = new Sunny.UI.UILabel[16] { labOutput_1, labOutput_2, labOutput_3, labOutput_4, labOutput_5, labOutput_6, labOutput_7, labOutput_8, labOutput_9, labOutput_10, labOutput_11, labOutput_12, labOutput_13, labOutput_14, labOutput_15, labOutput_16 };

                string num = uiComboBox3.Text.Substring(0, uiComboBox3.Text.IndexOf("-"));

                for (int i = 0; i < 16; i++)
                {
                    labInputs[i].Text = (Convert.ToInt32(num) + i).ToString();
                    labOutputs[i].Text = (Convert.ToInt32(num) + i).ToString();
                }
            }
            catch (Exception)
            {


            }
            
        }

        private void uiLabel6_Click(object sender, EventArgs e)
        {

        }

        private void uiButton1_Click_1(object sender, EventArgs e)
        {
            
        }

        private void uiButton1_MouseDown(object sender, MouseEventArgs e)
        {
            // 
            AxisVel axisVel = new AxisVel();

            axisVel.RunSpeed = Convert.ToInt32(uiComboBox4.Text);
            motion.SetSpd(Convert.ToInt32(uiComboBox2.Text), axisVel);
            motion.Jog(Convert.ToInt32(uiComboBox2.Text), cMainModel.MotionDir.CW);
        }

        private void uiButton2_MouseDown(object sender, MouseEventArgs e)
        {
            AxisVel axisVel = new AxisVel();

            axisVel.RunSpeed = Convert.ToInt32(uiComboBox4.Text);
            motion.SetSpd(Convert.ToInt32(uiComboBox2.Text), axisVel);
            motion.Jog(Convert.ToInt32(uiComboBox2.Text), cMainModel.MotionDir.CCW);
        }

        private void uiButton1_MouseUp(object sender, MouseEventArgs e)
        {
            motion.Stop(Convert.ToInt32(uiComboBox2.Text));
        }

        private void uiButton2_MouseUp(object sender, MouseEventArgs e)
        {
            motion.Stop(Convert.ToInt32(uiComboBox2.Text));
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (this.Visible)
            {
                try
                {
                    try
                    {
                        uiTextBox1.Text = motion.GetActualPos(Convert.ToInt32(uiComboBox2.Text)).ToString("f4");

                    }
                    catch (Exception)
                    {

                    }
                    

                    Sunny.UI.UILedBulb[] ledInputs = new Sunny.UI.UILedBulb[16] { ledInput_1, ledInput_2, ledInput_3, ledInput_4, ledInput_5, ledInput_6, ledInput_7, ledInput_8, ledInput_9, ledInput_10, ledInput_11, ledInput_12, ledInput_13, ledInput_14, ledInput_15, ledInput_16 };
                    Sunny.UI.UILedBulb[] ledOutputs = new Sunny.UI.UILedBulb[16] { ledOutput_1, ledOutput_2, ledOutput_3, ledOutput_4, ledOutput_5, ledOutput_6, ledOutput_7, ledOutput_8, ledOutput_9, ledOutput_10, ledOutput_11, ledOutput_12, ledOutput_13, ledOutput_14, ledOutput_15, ledOutput_16 };



                    string num = uiComboBox3.Text.Substring(0, uiComboBox3.Text.IndexOf("-"));
                    for (int i = 0; i < 16; i++)
                    {
                        if (motion.GetInput(Convert.ToInt32(num) + i))
                        {
                            ledInputs[i].On = true;
                        }
                        else
                        {
                            ledInputs[i].On = false;
                        }
                        if (motion.GetOutPut(Convert.ToInt32(num) + i))
                        {
                            ledOutputs[i].On = true;
                        }
                        else
                        {
                            ledOutputs[i].On = false;
                        }

                    }
                }
                catch (Exception)
                {


                }
                

            }
        }

        private void uiComboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void uiComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                motion.setting.ConnectNo = Convert.ToUInt16(uiComboBox1.Text);
            }
            catch (Exception)
            {

            }
        }

        private void uiComboBox4_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void uiTextBox1_TextChanged_1(object sender, EventArgs e)
        {

        }



    }
}
