
namespace cUserForm
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.uiTabControl1 = new Sunny.UI.UITabControl();
            this.tabPage4 = new System.Windows.Forms.TabPage();
            this.uiTableLayoutPanel1 = new Sunny.UI.UITableLayoutPanel();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.uiGroupBox1 = new Sunny.UI.UIGroupBox();
            this.uiRichTextBox2 = new Sunny.UI.UIRichTextBox();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.tbx_FlowBuildPath = new Sunny.UI.UITextBox();
            this.uiLabel2 = new Sunny.UI.UILabel();
            this.tbx_VisionNum = new Sunny.UI.UITextBox();
            this.uiLabel1 = new Sunny.UI.UILabel();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.panel1 = new System.Windows.Forms.Panel();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.uiButton1 = new Sunny.UI.UIButton();
            this.uiButton2 = new Sunny.UI.UIButton();
            this.uiTabControl1.SuspendLayout();
            this.tabPage4.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.uiGroupBox1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.tabPage3.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // uiTabControl1
            // 
            this.uiTabControl1.Controls.Add(this.tabPage4);
            this.uiTabControl1.Controls.Add(this.tabPage1);
            this.uiTabControl1.Controls.Add(this.tabPage2);
            this.uiTabControl1.Controls.Add(this.tabPage3);
            this.uiTabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiTabControl1.DrawMode = System.Windows.Forms.TabDrawMode.OwnerDrawFixed;
            this.uiTabControl1.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiTabControl1.ItemSize = new System.Drawing.Size(200, 50);
            this.uiTabControl1.Location = new System.Drawing.Point(3, 3);
            this.uiTabControl1.MainPage = "";
            this.uiTabControl1.MenuStyle = Sunny.UI.UIMenuStyle.Custom;
            this.uiTabControl1.Name = "uiTabControl1";
            this.uiTabControl1.SelectedIndex = 0;
            this.uiTabControl1.Size = new System.Drawing.Size(1397, 883);
            this.uiTabControl1.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            this.uiTabControl1.TabIndex = 5;
            this.uiTabControl1.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.uiTabControl1_MouseDoubleClick);
            // 
            // tabPage4
            // 
            this.tabPage4.Controls.Add(this.uiTableLayoutPanel1);
            this.tabPage4.Location = new System.Drawing.Point(0, 50);
            this.tabPage4.Name = "tabPage4";
            this.tabPage4.Size = new System.Drawing.Size(1397, 833);
            this.tabPage4.TabIndex = 3;
            this.tabPage4.Text = "视觉";
            this.tabPage4.UseVisualStyleBackColor = true;
            // 
            // uiTableLayoutPanel1
            // 
            this.uiTableLayoutPanel1.ColumnCount = 1;
            this.uiTableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.uiTableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiTableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.uiTableLayoutPanel1.Name = "uiTableLayoutPanel1";
            this.uiTableLayoutPanel1.RowCount = 1;
            this.uiTableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.uiTableLayoutPanel1.Size = new System.Drawing.Size(1397, 833);
            this.uiTableLayoutPanel1.TabIndex = 4;
            this.uiTableLayoutPanel1.TagString = null;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.uiGroupBox1);
            this.tabPage1.Location = new System.Drawing.Point(0, 50);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Size = new System.Drawing.Size(1397, 833);
            this.tabPage1.TabIndex = 4;
            this.tabPage1.Text = "程序Log";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // uiGroupBox1
            // 
            this.uiGroupBox1.Controls.Add(this.uiRichTextBox2);
            this.uiGroupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiGroupBox1.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiGroupBox1.Location = new System.Drawing.Point(0, 0);
            this.uiGroupBox1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.uiGroupBox1.MinimumSize = new System.Drawing.Size(1, 1);
            this.uiGroupBox1.Name = "uiGroupBox1";
            this.uiGroupBox1.Padding = new System.Windows.Forms.Padding(0, 32, 0, 0);
            this.uiGroupBox1.Size = new System.Drawing.Size(1397, 833);
            this.uiGroupBox1.TabIndex = 7;
            this.uiGroupBox1.Text = "Log";
            this.uiGroupBox1.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // uiRichTextBox2
            // 
            this.uiRichTextBox2.AutoWordSelection = true;
            this.uiRichTextBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiRichTextBox2.FillColor = System.Drawing.Color.White;
            this.uiRichTextBox2.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiRichTextBox2.Location = new System.Drawing.Point(0, 32);
            this.uiRichTextBox2.Margin = new System.Windows.Forms.Padding(0);
            this.uiRichTextBox2.MinimumSize = new System.Drawing.Size(2, 2);
            this.uiRichTextBox2.Name = "uiRichTextBox2";
            this.uiRichTextBox2.Padding = new System.Windows.Forms.Padding(2);
            this.uiRichTextBox2.Size = new System.Drawing.Size(1397, 801);
            this.uiRichTextBox2.TabIndex = 5;
            this.uiRichTextBox2.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.uiRichTextBox2.WordWrap = true;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.uiButton2);
            this.tabPage2.Controls.Add(this.uiButton1);
            this.tabPage2.Controls.Add(this.tbx_FlowBuildPath);
            this.tabPage2.Controls.Add(this.uiLabel2);
            this.tabPage2.Controls.Add(this.tbx_VisionNum);
            this.tabPage2.Controls.Add(this.uiLabel1);
            this.tabPage2.Location = new System.Drawing.Point(0, 50);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Size = new System.Drawing.Size(1397, 833);
            this.tabPage2.TabIndex = 5;
            this.tabPage2.Text = "界面参数设置";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // tbx_FlowBuildPath
            // 
            this.tbx_FlowBuildPath.ButtonSymbol = 61761;
            this.tbx_FlowBuildPath.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.tbx_FlowBuildPath.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.tbx_FlowBuildPath.Location = new System.Drawing.Point(125, 54);
            this.tbx_FlowBuildPath.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tbx_FlowBuildPath.Maximum = 2147483647D;
            this.tbx_FlowBuildPath.Minimum = -2147483648D;
            this.tbx_FlowBuildPath.MinimumSize = new System.Drawing.Size(1, 16);
            this.tbx_FlowBuildPath.Name = "tbx_FlowBuildPath";
            this.tbx_FlowBuildPath.ShowButton = true;
            this.tbx_FlowBuildPath.Size = new System.Drawing.Size(612, 35);
            this.tbx_FlowBuildPath.TabIndex = 4;
            this.tbx_FlowBuildPath.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.tbx_FlowBuildPath.ButtonClick += new System.EventHandler(this.tbx_FlowBuildPath_ButtonClick);
            this.tbx_FlowBuildPath.TextChanged += new System.EventHandler(this.uiTextBox1_TextChanged);
            // 
            // uiLabel2
            // 
            this.uiLabel2.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel2.Location = new System.Drawing.Point(9, 56);
            this.uiLabel2.Name = "uiLabel2";
            this.uiLabel2.Size = new System.Drawing.Size(122, 30);
            this.uiLabel2.TabIndex = 3;
            this.uiLabel2.Text = "前端exe路径：";
            this.uiLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tbx_VisionNum
            // 
            this.tbx_VisionNum.ButtonSymbol = 61761;
            this.tbx_VisionNum.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.tbx_VisionNum.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.tbx_VisionNum.Location = new System.Drawing.Point(125, 9);
            this.tbx_VisionNum.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tbx_VisionNum.Maximum = 2147483647D;
            this.tbx_VisionNum.Minimum = -2147483648D;
            this.tbx_VisionNum.MinimumSize = new System.Drawing.Size(1, 16);
            this.tbx_VisionNum.Name = "tbx_VisionNum";
            this.tbx_VisionNum.Size = new System.Drawing.Size(126, 35);
            this.tbx_VisionNum.TabIndex = 1;
            this.tbx_VisionNum.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.tbx_VisionNum.TextChanged += new System.EventHandler(this.tbx_VisionNum_TextChanged);
            // 
            // uiLabel1
            // 
            this.uiLabel1.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel1.Location = new System.Drawing.Point(9, 11);
            this.uiLabel1.Name = "uiLabel1";
            this.uiLabel1.Size = new System.Drawing.Size(122, 30);
            this.uiLabel1.TabIndex = 0;
            this.uiLabel1.Text = "视觉窗口数量：";
            this.uiLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.panel1);
            this.tabPage3.Location = new System.Drawing.Point(0, 50);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Size = new System.Drawing.Size(1397, 833);
            this.tabPage3.TabIndex = 6;
            this.tabPage3.Text = "流程拖拉拽(双击拖出)";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1397, 833);
            this.panel1.TabIndex = 0;
            this.panel1.Resize += new System.EventHandler(this.panel1_Resize);
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.uiTabControl1, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 71.29715F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1403, 889);
            this.tableLayoutPanel1.TabIndex = 6;
            // 
            // uiButton1
            // 
            this.uiButton1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.uiButton1.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiButton1.Location = new System.Drawing.Point(125, 107);
            this.uiButton1.MinimumSize = new System.Drawing.Size(1, 1);
            this.uiButton1.Name = "uiButton1";
            this.uiButton1.Size = new System.Drawing.Size(117, 37);
            this.uiButton1.TabIndex = 5;
            this.uiButton1.Text = "一键模板图";
            this.uiButton1.Click += new System.EventHandler(this.uiButton1_Click);
            // 
            // uiButton2
            // 
            this.uiButton2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.uiButton2.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiButton2.Location = new System.Drawing.Point(247, 107);
            this.uiButton2.MinimumSize = new System.Drawing.Size(1, 1);
            this.uiButton2.Name = "uiButton2";
            this.uiButton2.Size = new System.Drawing.Size(117, 37);
            this.uiButton2.TabIndex = 6;
            this.uiButton2.Text = "一键相机采图";
            this.uiButton2.Click += new System.EventHandler(this.uiButton2_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1403, 889);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "Form1";
            this.Symbol = 361749;
            this.Text = "用户界面";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.uiTabControl1.ResumeLayout(false);
            this.tabPage4.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.uiGroupBox1.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            this.tabPage3.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.TabPage tabPage4;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private Sunny.UI.UITableLayoutPanel uiTableLayoutPanel1;
        private System.Windows.Forms.TabPage tabPage1;
        private Sunny.UI.UIGroupBox uiGroupBox1;
        public Sunny.UI.UIRichTextBox uiRichTextBox2;
        private System.Windows.Forms.TabPage tabPage2;
        private Sunny.UI.UITextBox tbx_VisionNum;
        private Sunny.UI.UILabel uiLabel1;
        private System.Windows.Forms.TabPage tabPage3;
        private Sunny.UI.UITextBox tbx_FlowBuildPath;
        private Sunny.UI.UILabel uiLabel2;
        public System.Windows.Forms.Panel panel1;
        public Sunny.UI.UITabControl uiTabControl1;
        private Sunny.UI.UIButton uiButton2;
        private Sunny.UI.UIButton uiButton1;
    }
}