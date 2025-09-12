using System.Drawing;
using System.Windows.Forms;

namespace project___Uart_Assist
{
    partial class main
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.groupbox1 = new System.Windows.Forms.GroupBox();
            this.FlowControl = new System.Windows.Forms.ComboBox();
            this.DatabitCbb = new System.Windows.Forms.ComboBox();
            this.StopbitCbb = new System.Windows.Forms.ComboBox();
            this.CheckCbb = new System.Windows.Forms.ComboBox();
            this.BaudCbb = new System.Windows.Forms.ComboBox();
            this.PortCbb = new System.Windows.Forms.ComboBox();
            this.uartSwitch = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.groupbox2 = new System.Windows.Forms.GroupBox();
            this.checkBox4 = new System.Windows.Forms.CheckBox();
            this.checkBox3 = new System.Windows.Forms.CheckBox();
            this.checkBox2 = new System.Windows.Forms.CheckBox();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.ReceiveHex = new System.Windows.Forms.RadioButton();
            this.RecieveASCII = new System.Windows.Forms.RadioButton();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.textBoxLoopCycle = new System.Windows.Forms.TextBox();
            this.labelLoopMs = new System.Windows.Forms.Label();
            this.checkBox8 = new System.Windows.Forms.CheckBox();
            this.checkBox7 = new System.Windows.Forms.CheckBox();
            this.checkBox6 = new System.Windows.Forms.CheckBox();
            this.checkBox5 = new System.Windows.Forms.CheckBox();
            this.SendHex = new System.Windows.Forms.RadioButton();
            this.SendASCII = new System.Windows.Forms.RadioButton();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.reciveText = new System.Windows.Forms.RichTextBox();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.sendButton = new System.Windows.Forms.Button();
            this.sendText = new System.Windows.Forms.RichTextBox();
            this.serialPort1 = new System.IO.Ports.SerialPort(this.components);
            this.splitRight = new System.Windows.Forms.SplitContainer();
            this.groupbox1.SuspendLayout();
            this.groupbox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitRight)).BeginInit();
            this.splitRight.Panel1.SuspendLayout();
            this.splitRight.Panel2.SuspendLayout();
            this.splitRight.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupbox1
            // 
            this.groupbox1.Controls.Add(this.FlowControl);
            this.groupbox1.Controls.Add(this.DatabitCbb);
            this.groupbox1.Controls.Add(this.StopbitCbb);
            this.groupbox1.Controls.Add(this.CheckCbb);
            this.groupbox1.Controls.Add(this.BaudCbb);
            this.groupbox1.Controls.Add(this.PortCbb);
            this.groupbox1.Controls.Add(this.uartSwitch);
            this.groupbox1.Controls.Add(this.label6);
            this.groupbox1.Controls.Add(this.label5);
            this.groupbox1.Controls.Add(this.label4);
            this.groupbox1.Controls.Add(this.label3);
            this.groupbox1.Controls.Add(this.label2);
            this.groupbox1.Controls.Add(this.label1);
            this.groupbox1.Location = new System.Drawing.Point(10, 9);
            this.groupbox1.Margin = new System.Windows.Forms.Padding(2);
            this.groupbox1.Name = "groupbox1";
            this.groupbox1.Padding = new System.Windows.Forms.Padding(2);
            this.groupbox1.Size = new System.Drawing.Size(245, 370);
            this.groupbox1.TabIndex = 14;
            this.groupbox1.TabStop = false;
            this.groupbox1.Text = "串口设置";
            // 
            // FlowControl
            // 
            this.FlowControl.FormattingEnabled = true;
            this.FlowControl.Location = new System.Drawing.Point(84, 226);
            this.FlowControl.Margin = new System.Windows.Forms.Padding(2);
            this.FlowControl.Name = "FlowControl";
            this.FlowControl.Size = new System.Drawing.Size(150, 26);
            this.FlowControl.TabIndex = 12;
            // 
            // DatabitCbb
            // 
            this.DatabitCbb.FormattingEnabled = true;
            this.DatabitCbb.Location = new System.Drawing.Point(84, 147);
            this.DatabitCbb.Margin = new System.Windows.Forms.Padding(2);
            this.DatabitCbb.Name = "DatabitCbb";
            this.DatabitCbb.Size = new System.Drawing.Size(150, 26);
            this.DatabitCbb.TabIndex = 11;
            // 
            // StopbitCbb
            // 
            this.StopbitCbb.FormattingEnabled = true;
            this.StopbitCbb.Location = new System.Drawing.Point(84, 188);
            this.StopbitCbb.Margin = new System.Windows.Forms.Padding(2);
            this.StopbitCbb.Name = "StopbitCbb";
            this.StopbitCbb.Size = new System.Drawing.Size(150, 26);
            this.StopbitCbb.TabIndex = 10;
            // 
            // CheckCbb
            // 
            this.CheckCbb.FormattingEnabled = true;
            this.CheckCbb.Location = new System.Drawing.Point(84, 109);
            this.CheckCbb.Margin = new System.Windows.Forms.Padding(2);
            this.CheckCbb.Name = "CheckCbb";
            this.CheckCbb.Size = new System.Drawing.Size(150, 26);
            this.CheckCbb.TabIndex = 9;
            // 
            // BaudCbb
            // 
            this.BaudCbb.FormattingEnabled = true;
            this.BaudCbb.Location = new System.Drawing.Point(84, 75);
            this.BaudCbb.Margin = new System.Windows.Forms.Padding(2);
            this.BaudCbb.Name = "BaudCbb";
            this.BaudCbb.Size = new System.Drawing.Size(150, 26);
            this.BaudCbb.TabIndex = 8;
            // 
            // PortCbb
            // 
            this.PortCbb.FormattingEnabled = true;
            this.PortCbb.Location = new System.Drawing.Point(84, 42);
            this.PortCbb.Margin = new System.Windows.Forms.Padding(2);
            this.PortCbb.Name = "PortCbb";
            this.PortCbb.Size = new System.Drawing.Size(150, 26);
            this.PortCbb.TabIndex = 7;
            // 
            // uartSwitch
            // 
            this.uartSwitch.Location = new System.Drawing.Point(13, 266);
            this.uartSwitch.Margin = new System.Windows.Forms.Padding(2);
            this.uartSwitch.Name = "uartSwitch";
            this.uartSwitch.Size = new System.Drawing.Size(220, 74);
            this.uartSwitch.TabIndex = 6;
            this.uartSwitch.Text = "打开";
            this.uartSwitch.UseVisualStyleBackColor = true;
            this.uartSwitch.Click += new System.EventHandler(this.uartSwitch_change);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(5, 232);
            this.label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(62, 18);
            this.label6.TabIndex = 5;
            this.label6.Text = "控制位";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(5, 194);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(62, 18);
            this.label5.TabIndex = 4;
            this.label5.Text = "停止位";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(5, 153);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(62, 18);
            this.label4.TabIndex = 3;
            this.label4.Text = "数据位";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(5, 115);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(62, 18);
            this.label3.TabIndex = 2;
            this.label3.Text = "校验位";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(5, 81);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(62, 18);
            this.label2.TabIndex = 1;
            this.label2.Text = "波特率";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(5, 44);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(62, 18);
            this.label1.TabIndex = 0;
            this.label1.Text = "端口号";
            // 
            // groupbox2
            // 
            this.groupbox2.Controls.Add(this.checkBox4);
            this.groupbox2.Controls.Add(this.checkBox3);
            this.groupbox2.Controls.Add(this.checkBox2);
            this.groupbox2.Controls.Add(this.checkBox1);
            this.groupbox2.Controls.Add(this.ReceiveHex);
            this.groupbox2.Controls.Add(this.RecieveASCII);
            this.groupbox2.Location = new System.Drawing.Point(10, 384);
            this.groupbox2.Margin = new System.Windows.Forms.Padding(2);
            this.groupbox2.Name = "groupbox2";
            this.groupbox2.Padding = new System.Windows.Forms.Padding(2);
            this.groupbox2.Size = new System.Drawing.Size(245, 238);
            this.groupbox2.TabIndex = 15;
            this.groupbox2.TabStop = false;
            this.groupbox2.Text = "接收设置";
            // 
            // checkBox4
            // 
            this.checkBox4.AutoSize = true;
            this.checkBox4.Location = new System.Drawing.Point(13, 151);
            this.checkBox4.Name = "checkBox4";
            this.checkBox4.Size = new System.Drawing.Size(160, 22);
            this.checkBox4.TabIndex = 5;
            this.checkBox4.Text = "接收保存到文件";
            this.checkBox4.UseVisualStyleBackColor = true;
            // 
            // checkBox3
            // 
            this.checkBox3.AutoSize = true;
            this.checkBox3.Location = new System.Drawing.Point(13, 123);
            this.checkBox3.Name = "checkBox3";
            this.checkBox3.Size = new System.Drawing.Size(160, 22);
            this.checkBox3.TabIndex = 4;
            this.checkBox3.Text = "接收数据不显示";
            this.checkBox3.UseVisualStyleBackColor = true;
            // 
            // checkBox2
            // 
            this.checkBox2.AutoSize = true;
            this.checkBox2.Location = new System.Drawing.Point(13, 95);
            this.checkBox2.Name = "checkBox2";
            this.checkBox2.Size = new System.Drawing.Size(160, 22);
            this.checkBox2.TabIndex = 3;
            this.checkBox2.Text = "接受区自动换行";
            this.checkBox2.UseVisualStyleBackColor = true;
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Location = new System.Drawing.Point(13, 67);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(160, 22);
            this.checkBox1.TabIndex = 2;
            this.checkBox1.Text = "按日志模式显示";
            this.checkBox1.UseVisualStyleBackColor = true;
            // 
            // ReceiveHex
            // 
            this.ReceiveHex.AutoSize = true;
            this.ReceiveHex.Location = new System.Drawing.Point(144, 26);
            this.ReceiveHex.Name = "ReceiveHex";
            this.ReceiveHex.Size = new System.Drawing.Size(60, 22);
            this.ReceiveHex.TabIndex = 1;
            this.ReceiveHex.TabStop = true;
            this.ReceiveHex.Text = "HEX";
            this.ReceiveHex.UseVisualStyleBackColor = true;
            this.ReceiveHex.CheckedChanged += new System.EventHandler(this.ReceiveHex_CheckedChanged);
            // 
            // RecieveASCII
            // 
            this.RecieveASCII.AutoSize = true;
            this.RecieveASCII.Checked = true;
            this.RecieveASCII.Location = new System.Drawing.Point(13, 26);
            this.RecieveASCII.Name = "RecieveASCII";
            this.RecieveASCII.Size = new System.Drawing.Size(78, 22);
            this.RecieveASCII.TabIndex = 0;
            this.RecieveASCII.TabStop = true;
            this.RecieveASCII.Text = "ASCII";
            this.RecieveASCII.UseVisualStyleBackColor = true;
            this.RecieveASCII.CheckedChanged += new System.EventHandler(this.RecieveASCII_CheckedChanged);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.textBoxLoopCycle);
            this.groupBox3.Controls.Add(this.labelLoopMs);
            this.groupBox3.Controls.Add(this.checkBox8);
            this.groupBox3.Controls.Add(this.checkBox7);
            this.groupBox3.Controls.Add(this.checkBox6);
            this.groupBox3.Controls.Add(this.checkBox5);
            this.groupBox3.Controls.Add(this.SendHex);
            this.groupBox3.Controls.Add(this.SendASCII);
            this.groupBox3.Location = new System.Drawing.Point(10, 627);
            this.groupBox3.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox3.Size = new System.Drawing.Size(245, 253);
            this.groupBox3.TabIndex = 0;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "发送设置";
            // 
            // textBoxLoopCycle
            // 
            this.textBoxLoopCycle.Location = new System.Drawing.Point(120, 163);
            this.textBoxLoopCycle.Name = "textBoxLoopCycle";
            this.textBoxLoopCycle.Size = new System.Drawing.Size(60, 28);
            this.textBoxLoopCycle.TabIndex = 8;
            this.textBoxLoopCycle.Text = "1000";
            // 
            // labelLoopMs
            // 
            this.labelLoopMs.AutoSize = true;
            this.labelLoopMs.Location = new System.Drawing.Point(185, 167);
            this.labelLoopMs.Name = "labelLoopMs";
            this.labelLoopMs.Size = new System.Drawing.Size(26, 18);
            this.labelLoopMs.TabIndex = 9;
            this.labelLoopMs.Text = "ms";
            // 
            // checkBox8
            // 
            this.checkBox8.AutoSize = true;
            this.checkBox8.Location = new System.Drawing.Point(13, 163);
            this.checkBox8.Name = "checkBox8";
            this.checkBox8.Size = new System.Drawing.Size(106, 22);
            this.checkBox8.TabIndex = 7;
            this.checkBox8.Text = "循环周期";
            this.checkBox8.UseVisualStyleBackColor = true;
            this.checkBox8.CheckedChanged += new System.EventHandler(this.checkBoxLoop_CheckedChanged);
            // 
            // checkBox7
            // 
            this.checkBox7.AutoSize = true;
            this.checkBox7.Location = new System.Drawing.Point(13, 135);
            this.checkBox7.Name = "checkBox7";
            this.checkBox7.Size = new System.Drawing.Size(160, 22);
            this.checkBox7.TabIndex = 6;
            this.checkBox7.Text = "打开文件数据源";
            this.checkBox7.UseVisualStyleBackColor = true;
            // 
            // checkBox6
            // 
            this.checkBox6.AutoSize = true;
            this.checkBox6.Location = new System.Drawing.Point(13, 107);
            this.checkBox6.Name = "checkBox6";
            this.checkBox6.Size = new System.Drawing.Size(160, 22);
            this.checkBox6.TabIndex = 5;
            this.checkBox6.Text = "自动发送附加位";
            this.checkBox6.UseVisualStyleBackColor = true;
            // 
            // checkBox5
            // 
            this.checkBox5.AutoSize = true;
            this.checkBox5.Location = new System.Drawing.Point(13, 79);
            this.checkBox5.Name = "checkBox5";
            this.checkBox5.Size = new System.Drawing.Size(160, 22);
            this.checkBox5.TabIndex = 4;
            this.checkBox5.Text = "转义符指令解析";
            this.checkBox5.UseVisualStyleBackColor = true;
            // 
            // SendHex
            // 
            this.SendHex.AutoSize = true;
            this.SendHex.Location = new System.Drawing.Point(144, 35);
            this.SendHex.Name = "SendHex";
            this.SendHex.Size = new System.Drawing.Size(60, 22);
            this.SendHex.TabIndex = 3;
            this.SendHex.TabStop = true;
            this.SendHex.Text = "HEX";
            this.SendHex.UseVisualStyleBackColor = true;
            this.SendHex.CheckedChanged += new System.EventHandler(this.SendHex_CheckedChanged);
            // 
            // SendASCII
            // 
            this.SendASCII.AutoSize = true;
            this.SendASCII.Checked = true;
            this.SendASCII.Location = new System.Drawing.Point(13, 35);
            this.SendASCII.Name = "SendASCII";
            this.SendASCII.Size = new System.Drawing.Size(78, 22);
            this.SendASCII.TabIndex = 2;
            this.SendASCII.TabStop = true;
            this.SendASCII.Text = "ASCII";
            this.SendASCII.UseVisualStyleBackColor = true;
            this.SendASCII.CheckedChanged += new System.EventHandler(this.SendASCII_CheckedChanged);
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.reciveText);
            this.groupBox4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox4.Location = new System.Drawing.Point(0, 0);
            this.groupBox4.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox4.Size = new System.Drawing.Size(650, 734);
            this.groupBox4.TabIndex = 0;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "数据日志";
            // 
            // reciveText
            // 
            this.reciveText.Dock = System.Windows.Forms.DockStyle.Fill;
            this.reciveText.Location = new System.Drawing.Point(2, 22);
            this.reciveText.Margin = new System.Windows.Forms.Padding(2);
            this.reciveText.Name = "reciveText";
            this.reciveText.Size = new System.Drawing.Size(646, 710);
            this.reciveText.TabIndex = 0;
            this.reciveText.Text = "";
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.sendButton);
            this.groupBox5.Controls.Add(this.sendText);
            this.groupBox5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox5.Location = new System.Drawing.Point(0, 0);
            this.groupBox5.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox5.Size = new System.Drawing.Size(650, 133);
            this.groupBox5.TabIndex = 0;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "数据发送";
            // 
            // sendButton
            // 
            this.sendButton.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.sendButton.Location = new System.Drawing.Point(541, 22);
            this.sendButton.Margin = new System.Windows.Forms.Padding(2);
            this.sendButton.Name = "sendButton";
            this.sendButton.Size = new System.Drawing.Size(105, 111);
            this.sendButton.TabIndex = 1;
            this.sendButton.Text = "发送";
            this.sendButton.UseVisualStyleBackColor = true;
            this.sendButton.Click += new System.EventHandler(this.sendButton_Click);
            // 
            // sendText
            // 
            this.sendText.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.sendText.Location = new System.Drawing.Point(5, 22);
            this.sendText.Margin = new System.Windows.Forms.Padding(2);
            this.sendText.Name = "sendText";
            this.sendText.Size = new System.Drawing.Size(532, 112);
            this.sendText.TabIndex = 0;
            this.sendText.Text = "";
            // 
            // splitRight
            // 
            this.splitRight.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.splitRight.Location = new System.Drawing.Point(283, 9);
            this.splitRight.Name = "splitRight";
            this.splitRight.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitRight.Panel1
            // 
            this.splitRight.Panel1.Controls.Add(this.groupBox4);
            // 
            // splitRight.Panel2
            // 
            this.splitRight.Panel2.Controls.Add(this.groupBox5);
            this.splitRight.Size = new System.Drawing.Size(650, 871);
            this.splitRight.SplitterDistance = 734; // 保持原日志高度
            this.splitRight.TabIndex = 100;
            // 
            // main
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(943, 909);
            this.Controls.Add(this.splitRight);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupbox2);
            this.Controls.Add(this.groupbox1);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.MinimumSize = new System.Drawing.Size(943, 950);
            this.Name = "main";
            this.Text = "串口助手";
            this.groupbox1.ResumeLayout(false);
            this.groupbox1.PerformLayout();
            this.groupbox2.ResumeLayout(false);
            this.groupbox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout(); 
            this.groupBox4.ResumeLayout(false);
            this.groupBox5.ResumeLayout(false);
            this.splitRight.Panel1.ResumeLayout(false);
            this.splitRight.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitRight)).EndInit();
            this.splitRight.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private ComboBox FlowControl;
        private GroupBox groupbox1;
        private GroupBox groupbox2;
        private GroupBox groupBox3;
        private GroupBox groupBox4;
        private GroupBox groupBox5;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private Button uartSwitch;
        private RichTextBox reciveText;
        private Button sendButton;
        private RichTextBox sendText;
        private ComboBox DatabitCbb;
        private ComboBox StopbitCbb;
        private ComboBox CheckCbb;
        private ComboBox BaudCbb;
        private ComboBox PortCbb;
        private System.IO.Ports.SerialPort serialPort1;
        private RadioButton ReceiveHex;
        private RadioButton RecieveASCII;
        private RadioButton SendHex;
        private RadioButton SendASCII;
        private CheckBox checkBox4;
        private CheckBox checkBox3;
        private CheckBox checkBox2;
        private CheckBox checkBox1;
        private CheckBox checkBox8;
        private CheckBox checkBox7;
        private CheckBox checkBox6;
        private CheckBox checkBox5;
        private TextBox textBoxLoopCycle;
        private Label labelLoopMs;
        private SplitContainer splitRight;

    }
}
