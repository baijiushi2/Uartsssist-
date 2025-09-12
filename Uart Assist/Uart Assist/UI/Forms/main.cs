using System;
using System.Drawing;
using System.IO.Ports;
using System.Text;
using System.Windows.Forms;
using Uart_Assist.UI.Controls;

namespace project___Uart_Assist
{
    public partial class main : Form
    {
        private readonly SerialPortController _controller;
        private bool _sendHexMode;      // 当前发送模式
        private bool _receiveHexMode;   // 当前接收展示模式
        private bool _changingMode;     // 防止递归事件
        private Timer _pollTimer;       // 接收轮询定时器

        public main()
        {
            InitializeComponent();
            _controller = new SerialPortController();
            // 订阅循环发送事件：在 UI 线程安全追加日志
            _controller.LoopSent += (raw, isHex) =>
            {
                if (InvokeRequired)
                    BeginInvoke(new Action(() => AppendSendLog(raw)));
                else
                    AppendSendLog(raw);
            };
            InitUi();
            InitTimers();
        }

        #region 初始化
        private void InitUi()
        {
            // 串口枚举
            PortCbb.Items.Clear();
            PortCbb.Items.AddRange(_controller.AvailablePorts);
            if (PortCbb.Items.Count > 0) PortCbb.SelectedIndex = 0;

            BaudCbb.Items.AddRange(new object[] {"110","300","600","1200","2400","4800","9600","14400","19200","38400","57600","115200"});
            BaudCbb.SelectedItem = "9600";

            CheckCbb.Items.AddRange(new object[] {"None","Odd","Even","Mark","Space"});
            CheckCbb.SelectedItem = "None";

            DatabitCbb.Items.AddRange(new object[] {"5","6","7","8"});
            DatabitCbb.SelectedItem = "8";

            StopbitCbb.Items.AddRange(new object[] {"1","1.5","2"});
            StopbitCbb.SelectedItem = "1";

            FlowControl.Items.AddRange(new object[] {"None","XON/XOFF","RTS/CTS","DTR/DSR"});
            FlowControl.SelectedItem = "None";

            SendASCII.Checked = true;
            RecieveASCII.Checked = true;
            textBoxLoopCycle.Text = "1000";
            textBoxLoopCycle.Enabled = true;
        }

        private void InitTimers()
        {
            _pollTimer = new Timer { Interval = 100 };
            _pollTimer.Tick += (s, e) => PollReceive();
        }
        #endregion

        #region 打开关闭串口
        private void uartSwitch_change(object sender, EventArgs e)
        {
            if (_controller.IsOpen)
            {
                try { _controller.Close(); SetConfigEnabled(true); uartSwitch.Text = "打开"; }
                catch (Exception ex) { MessageBox.Show("关闭失败:\r\n" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error); }
                return;
            }

            try
            {
                string port = PortCbb.SelectedItem?.ToString();
                int baud = int.Parse(BaudCbb.SelectedItem.ToString());
                Parity parity = (Parity)Enum.Parse(typeof(Parity), CheckCbb.SelectedItem.ToString());
                int dataBits = int.Parse(DatabitCbb.SelectedItem.ToString());
                StopBits stopBits = StopbitCbb.SelectedItem.ToString() == "1" ? StopBits.One : StopbitCbb.SelectedItem.ToString() == "1.5" ? StopBits.OnePointFive : StopBits.Two;
                Handshake hs = Handshake.None;
                switch (FlowControl.SelectedItem.ToString())
                {
                    case "XON/XOFF": hs = Handshake.XOnXOff; break;
                    case "RTS/CTS": hs = Handshake.RequestToSend; break;
                    case "DTR/DSR": hs = Handshake.RequestToSendXOnXOff; break;
                }

                _controller.Configure(port, baud, parity, dataBits, stopBits, hs);
                _controller.Open();
                SetConfigEnabled(false);
                uartSwitch.Text = "关闭";
                _pollTimer.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show("打开失败:\r\n" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetConfigEnabled(bool en)
        {
            PortCbb.Enabled = en; BaudCbb.Enabled = en; CheckCbb.Enabled = en; DatabitCbb.Enabled = en; StopbitCbb.Enabled = en; FlowControl.Enabled = en;
        }
        #endregion

        #region 发送
        private void sendButton_Click(object sender, EventArgs e)
        {
            if (!_controller.IsOpen) { MessageBox.Show("请先打开串口", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }

            bool loop = checkBox8.Checked;
            string text = sendText.Text.Trim();
            if (string.IsNullOrEmpty(text)) return;

            if (loop)
            {
                try
                {
                    int interval = int.Parse(textBoxLoopCycle.Text);
                    if (_controller.IsLoopSending) { _controller.StopLoop(); sendButton.Text = "发送"; }
                    else { _controller.StartLoop(text, interval, _sendHexMode); sendButton.Text = "停止发送"; }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("循环发送失败:\r\n" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                try { _controller.Send(text, _sendHexMode); AppendSendLog(text); }
                catch (Exception ex) { MessageBox.Show("发送失败:\r\n" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
        }
        #endregion

        #region 接收
        private void PollReceive()
        {
            try
            {
                if (!_controller.IsOpen) return;
                var data = _controller.ReadAvailable();
                if (data.Length == 0) return;
                string ts = DateTime.Now.ToString("[HH:mm:ss.fff]");
                AppendLog(ts + " # 接收", Color.Blue);
                if (_receiveHexMode) AppendLog(BytesToHex(data), Color.Blue); else AppendLog(Encoding.UTF8.GetString(data), Color.Blue);
            }
            catch (Exception ex)
            {
                _pollTimer.Stop();
                MessageBox.Show("接收失败:\r\n" + ex.Message, "接收错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion

        #region 模式切换
        private void SendHex_CheckedChanged(object sender, EventArgs e)
        {
            if (_changingMode || !SendHex.Checked) return;
            ApplySendMode(true);
        }
        private void SendASCII_CheckedChanged(object sender, EventArgs e)
        {
            if (_changingMode || !SendASCII.Checked) return;
            ApplySendMode(false);
        }
        private void ApplySendMode(bool toHex)
        {
            _changingMode = true;
            try
            {
                string src = sendText.Text;
                try { sendText.Text = _controller.ConvertText(src, toHex); _sendHexMode = toHex; }
                catch (Exception ex)
                {
                    MessageBox.Show("模式转换失败:\r\n" + ex.Message, "转换错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    if (toHex) { SendASCII.Checked = true; _sendHexMode = false; } else { SendHex.Checked = true; _sendHexMode = true; }
                }
                finally
                {
                    if (_sendHexMode) { if (!SendHex.Checked) SendHex.Checked = true; if (SendASCII.Checked) SendASCII.Checked = false; }
                    else { if (!SendASCII.Checked) SendASCII.Checked = true; if (SendHex.Checked) SendHex.Checked = false; }
                }
            }
            finally { _changingMode = false; }
        }
        private void ReceiveHex_CheckedChanged(object sender, EventArgs e)
        {
            if (ReceiveHex.Checked) { _receiveHexMode = true; RecieveASCII.Checked = false; }
        }
        private void RecieveASCII_CheckedChanged(object sender, EventArgs e)
        {
            if (RecieveASCII.Checked) { _receiveHexMode = false; ReceiveHex.Checked = false; }
        }
        private void checkBoxLoop_CheckedChanged(object sender, EventArgs e)
        {
            textBoxLoopCycle.Enabled = checkBox8.Checked;
            if (!checkBox8.Checked && _controller.IsLoopSending) { _controller.StopLoop(); sendButton.Text = "发送"; }
        }
        #endregion

        #region 日志/工具
        private void AppendSendLog(string content)
        {
            string ts = DateTime.Now.ToString("[HH:mm:ss.fff]");
            AppendLog(ts + " # 发送", Color.Green);
            AppendLog(content, Color.Green);
        }
        private void AppendLog(string text, Color? color = null)
        {
            reciveText.SelectionColor = color ?? reciveText.ForeColor;
            reciveText.AppendText(text + Environment.NewLine);
            reciveText.SelectionColor = reciveText.ForeColor;
            reciveText.ScrollToCaret();
        }
        private string BytesToHex(byte[] data)
        {
            if (data == null || data.Length == 0) return string.Empty;
            var sb = new StringBuilder();
            for (int i = 0; i < data.Length; i++) { if (i > 0) sb.Append(' '); sb.Append(data[i].ToString("X2")); }
            return sb.ToString();
        }
        #endregion
    }
}