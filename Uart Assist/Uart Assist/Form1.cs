using System;
using System.IO.Ports;
using System.Windows.Forms;

namespace project___Uart_Assist
{
    public partial class Form1 : Form
    {
        private SerialPort _serialPort;

        public Form1()
        {
            InitializeComponent();
            Form1_Load(this, EventArgs.Empty);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // 读取电脑上的串口
            PortCbb.Items.Clear();
            PortCbb.Items.AddRange(SerialPort.GetPortNames());
            if (PortCbb.Items.Count > 0)
                PortCbb.SelectedIndex = 0;

            // 波特率
            BaudCbb.Items.Clear();
            BaudCbb.Items.AddRange(new object[] { "110", "300", "600", "1200", "2400", "4800", "9600", "14400", "19200" });
            BaudCbb.SelectedIndex = 6; // 默认9600

            // 校验位
            CheckCbb.Items.Clear();
            CheckCbb.Items.AddRange(new object[] { "None", "Odd", "Even", "Mark", "Space" });
            CheckCbb.SelectedIndex = 0;

            // 数据位
            DatabitCbb.Items.Clear();
            DatabitCbb.Items.AddRange(new object[] { "5", "6", "7", "8" });
            DatabitCbb.SelectedIndex = 0;


            // 停止位
            StopbitCbb.Items.Clear();
            StopbitCbb.Items.AddRange(new object[] { "1", "1.5", "2" });
            StopbitCbb.SelectedIndex = 0;

            // 流控制
            if (FlowControl != null)
            {
                FlowControl.Items.Clear();
                FlowControl.Items.AddRange(new object[] {
                    "None", "XON/XOFF", "RTS/CTS", "DTR/DSR",
                    "RTS/CTS/XON/XOFF", "DTR/DSR/XON/XOFF"
                });
                FlowControl.SelectedIndex = 0;
            }
        }

       

        private void button1_Click_1(object sender, EventArgs e)
        {
            // 如果串口已存在且已打开，执行关闭操作
            if (_serialPort != null && _serialPort.IsOpen)
            {
                try
                {
                    _serialPort.Close();
                    _serialPort.Dispose();
                    _serialPort = null;
                    button1.Text = "打开串口";
                    MessageBox.Show("串口已关闭。");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("串口关闭失败：" + ex.Message);
                }

                return;
            }

            // 准备打开串口：先做必要的检查
            var portName = PortCbb.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(portName))
            {
                MessageBox.Show("请先选择端口号。");
                return;
            }

            var baudStr = BaudCbb.SelectedItem?.ToString() ?? "9600";
            int baud;
            if (!int.TryParse(baudStr, out baud))
            {
                MessageBox.Show("波特率无效。");
                return;
            }

            var parityStr = CheckCbb.SelectedItem?.ToString() ?? "None";
            Parity parity;
            try
            {
                parity = (Parity)Enum.Parse(typeof(Parity), parityStr, true);
            }
            catch
            {
                MessageBox.Show("校验位无效。");
                return;
            }

            var dataBitsStr = DatabitCbb.SelectedItem?.ToString() ?? "8";
            int dataBits;
            if (!int.TryParse(dataBitsStr, out dataBits))
            {
                MessageBox.Show("数据位无效。");
                return;
            }

            var stopBitsStr = StopbitCbb.SelectedItem?.ToString() ?? "1";
            StopBits stopBits;
            if (stopBitsStr == "1")
                stopBits = StopBits.One;
            else if (stopBitsStr == "1.5")
                stopBits = StopBits.OnePointFive;
            else if (stopBitsStr == "2")
                stopBits = StopBits.Two;
            else
            {
                MessageBox.Show("停止位无效。");
                return;
            }

            try
            {
                // 如果上一次的 _serialPort 没被正确释放，这里再检查一次
                if (_serialPort != null && _serialPort.IsOpen)
                {
                    MessageBox.Show("串口已打开！");
                    return;
                }

                _serialPort = new SerialPort
                {
                    PortName = portName,
                    BaudRate = baud,
                    Parity = parity,
                    DataBits = dataBits,
                    StopBits = stopBits
                };

                if (FlowControl != null)
                {
                    switch (FlowControl.SelectedItem?.ToString())
                    {
                        case "None":
                            _serialPort.Handshake = Handshake.None;
                            break;
                        case "XON/XOFF":
                            _serialPort.Handshake = Handshake.XOnXOff;
                            break;
                        case "RTS/CTS":
                            _serialPort.Handshake = Handshake.RequestToSend;
                            break;
                        case "DTR/DSR":
                            // SerialPort 没有直接的 DTR/DSR 枚举，使用 RequestToSendXOnXOff 可能不准确，
                            // 保持与原实现的一致性或按需调整。
                            _serialPort.Handshake = Handshake.RequestToSendXOnXOff;
                            break;
                        default:
                            _serialPort.Handshake = Handshake.None;
                            break;
                    }
                }

                _serialPort.Open();
                button1.Text = "关闭串口";
            }
            catch (Exception ex)
            {
                MessageBox.Show("串口打开失败：" + ex.Message);
                // 如果打开失败，确保释放对象
                try
                {
                    if (_serialPort != null)
                    {
                        if (_serialPort.IsOpen) _serialPort.Close();
                        _serialPort.Dispose();
                        _serialPort = null;
                    }
                }
                catch { /* 忽略释放时的二次异常 */ }
            }
        }

        private void checkBox8_CheckedChanged(object sender, EventArgs e)
        {
            // 选中时禁用输入框，不选中时启用
            textBoxLoopCycle.Enabled = !checkBox8.Checked;
        }

        // 获取循环周期的方法（如在发送时用到）
        private int GetLoopCycle()
        {
            int cycle = 1000; // 默认值
            int.TryParse(textBoxLoopCycle.Text, out cycle);
            return cycle;
        }
    }
}
