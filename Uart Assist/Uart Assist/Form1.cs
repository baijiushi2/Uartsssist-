//using System;
//using System.Diagnostics;
//using System.Drawing;
//using System.IO.Ports;
//using System.Text;
//using System.Windows.Forms;

//namespace project___Uart_Assist
//{
//    public partial class Form1 : Form
//    {
//        private bool isReceivingHex = false;
//        private bool isSendingHex = false;
//        private bool isConversionEnabled = true; // 防止递归调用
//        private bool isLoopSending = false; // 添加一个字段表示是否正在循环发送
//        private System.Windows.Forms.Timer loopTimer = new System.Windows.Forms.Timer(); // 添加循环定时器

//        public Form1()
//        {
//            InitializeComponent();
//            Form1_Load(this, EventArgs.Empty);
//            // 初始化循环定时器
//            loopTimer.Tick += LoopTimer_Tick;
          

//        }


//        // 窗体加载时初始化串口参数
//        private void Form1_Load(object sender, EventArgs e)
//        {
//            // 读取电脑上的串口
//            PortCbb.Items.Clear();
//            PortCbb.Items.AddRange(SerialPort.GetPortNames());
//            if (PortCbb.Items.Count > 0)
//                PortCbb.SelectedIndex = 4;

//            // 波特率
//            BaudCbb.Items.Clear();
//            BaudCbb.Items.AddRange(new object[] { "110", "300", "600", "1200", "2400", "4800", "9600", "14400", "19200" });
//            BaudCbb.SelectedIndex = 6; // 默认9600
//            // 校验位
//            CheckCbb.Items.Clear();
//            CheckCbb.Items.AddRange(new object[] { "None", "Odd", "Even", "Mark", "Space" });
//            CheckCbb.SelectedIndex = 0;

//            // 数据位
//            DatabitCbb.Items.Clear();
//            DatabitCbb.Items.AddRange(new object[] { "5", "6", "7", "8" });
//            DatabitCbb.SelectedIndex = 3;


//            // 停止位
//            StopbitCbb.Items.Clear();
//            StopbitCbb.Items.AddRange(new object[] { "1", "1.5", "2" });
//            StopbitCbb.SelectedIndex = 0;

//            // 流控制
//            if (FlowControl != null)
//            {
//                FlowControl.Items.Clear();
//                FlowControl.Items.AddRange(new object[] {
//                    "None", "XON/XOFF", "RTS/CTS", "DTR/DSR",
//                    "RTS/CTS/XON/XOFF", "DTR/DSR/XON/XOFF"
//                });
//                FlowControl.SelectedIndex = 0;
//            }
//        }


//        // 打开或关闭串口
//        private void uartSwitch_change(object sender, EventArgs e)
//        {
//            // 如果串口已存在且已打开，执行关闭操作
//            if (serialPort1 != null && serialPort1.IsOpen)
//            {
//                try
//                {
//                    serialPort1.Close();
//                    serialPort1.Dispose();
//                    uartSwitch.Text = "打开串口";
//                    // 启用参数设置控件
//                    PortCbb.Enabled = true;
//                    BaudCbb.Enabled = true;
//                    CheckCbb.Enabled = true;
//                    DatabitCbb.Enabled = true;
//                    StopbitCbb.Enabled = true;
//                    FlowControl.Enabled = true;
//                    MessageBox.Show("串口已关闭。");
//                }
//                catch (Exception ex)
//                {
//                    MessageBox.Show("串口关闭失败：" + ex.Message);
//                }

//                return;
//            }

//            // 准备打开串口：先做必要的检查
//            var portName = PortCbb.SelectedItem?.ToString();
//            if (string.IsNullOrEmpty(portName))
//            {
//                MessageBox.Show("请先选择端口号。");
//                return;
//            }

//            var baudStr = BaudCbb.SelectedItem?.ToString() ?? "9600";
//            int baud;
//            if (!int.TryParse(baudStr, out baud))
//            {
//                MessageBox.Show("波特率无效。");
//                return;
//            }

//            var parityStr = CheckCbb.SelectedItem?.ToString() ?? "None";
//            Parity parity;
//            try
//            {
//                parity = (Parity)Enum.Parse(typeof(Parity), parityStr, true);
//            }
//            catch
//            {
//                MessageBox.Show("校验位无效。");
//                return;
//            }

//            var dataBitsStr = DatabitCbb.SelectedItem?.ToString() ?? "8";
//            int dataBits;
//            if (!int.TryParse(dataBitsStr, out dataBits))
//            {
//                MessageBox.Show("数据位无效。");
//                return;
//            }

//            var stopBitsStr = StopbitCbb.SelectedItem?.ToString() ?? "1";
//            StopBits stopBits;
//            if (stopBitsStr == "1")
//                stopBits = StopBits.One;
//            else if (stopBitsStr == "1.5")
//                stopBits = StopBits.OnePointFive;
//            else if (stopBitsStr == "2")
//                stopBits = StopBits.Two;
//            else
//            {
//                MessageBox.Show("停止位无效。");
//                return;
//            }

//            try
//            {
//                // 如果上一次的 serialPort1 没被正确释放，这里再检查一次
//                if (serialPort1 != null && serialPort1.IsOpen)
//                {
//                    MessageBox.Show("串口已打开！");
//                    return;
//                }


//                serialPort1.PortName = portName;
//                serialPort1.BaudRate = baud;
//                serialPort1.Parity = parity;
//                serialPort1.DataBits = dataBits;
//                serialPort1.StopBits = stopBits;


//                if (FlowControl != null)
//                {
//                    switch (FlowControl.SelectedItem?.ToString())
//                    {
//                        case "None":
//                            serialPort1.Handshake = Handshake.None;
//                            break;
//                        case "XON/XOFF":
//                            serialPort1.Handshake = Handshake.XOnXOff;
//                            break;
//                        case "RTS/CTS":
//                            serialPort1.Handshake = Handshake.RequestToSend;
//                            break;
//                        case "DTR/DSR":
//                            // SerialPort 没有直接的 DTR/DSR 枚举，使用 RequestToSendXOnXOff 可能不准确，
//                            // 保持与原实现的一致性或按需调整。
//                            serialPort1.Handshake = Handshake.RequestToSendXOnXOff;
//                            break;
//                        default:
//                            serialPort1.Handshake = Handshake.None;
//                            break;
//                    }
//                }

//                serialPort1.Open();
//                MessageBox.Show("串口已打开");
//                uartSwitch.Text = "关闭串口";
//                // 禁用参数设置控件
//                PortCbb.Enabled = false;
//                BaudCbb.Enabled = false;
//                CheckCbb.Enabled = false;
//                DatabitCbb.Enabled = false;
//                StopbitCbb.Enabled = false;
//                FlowControl.Enabled = false;
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("串口打开失败：" + ex.Message);
//                // 如果打开失败，确保释放对象
//                try
//                {
//                    if (serialPort1 != null)
//                    {
//                        if (serialPort1.IsOpen) serialPort1.Close();
//                        serialPort1.Dispose();
//                        serialPort1 = null;
//                    }
//                }
//                catch { /* 忽略释放时的二次异常 */ }
//            }
//        }


//        // 循环发送复选框状态改变事件
//        private void checkBox8_CheckedChanged(object sender, EventArgs e)
//        {
//            // 选中时禁用输入框，不选中时启用
//            textBoxLoopCycle.Enabled = !checkBox8.Checked;
//        }

//        // 串口数据接收事件
//        private void serialPort1_DataReceived(object sender, SerialDataReceivedEventArgs e)
//        {
//            if (reciveText.InvokeRequired)
//            {
//                reciveText.Invoke(new MethodInvoker(delegate { ProcessReceivedData(); }));
//            }
//            else
//            {
//                ProcessReceivedData();
//            }
//        }




//        // 发送按钮点击事件
//        private void serialPort1_DataSend(object sender, EventArgs e)
//        {

//            // 检查是否处于循环发送模式
//            if (isLoopSending)
//            {
//                StopLoopSending(); // 停止循环发送
//                return;
//            }

//            // 检查是否启用了循环发送
//            if (checkBox8.Checked)
//            {
//                // 获取循环周期
//                int cycle;
//                if (!int.TryParse(textBoxLoopCycle.Text, out cycle) || cycle <= 0)
//                {
//                    MessageBox.Show("请输入有效的循环周期（正整数）");
//                    return;
//                }

//                // 启动循环发送
//                loopTimer.Interval = cycle;
//                loopTimer.Start();
//                isLoopSending = true;
//                sendButton.Text = "停止发送"; // 更新按钮文本

//                // 立即发送一次
//                SendData();
//            }
//            else
//            {
//                // 单次发送模式
//                SendData();
//            }
//        }




//        #region Hex/Ascii模式监听器


//        private void SendHex_CheckedChanged(object sender, EventArgs e)
//        {
//            if (SendHex.Checked && isConversionEnabled)
//            {
//                isSendingHex = true;
//                try
//                {
//                    // 使用工具类进行转换
//                    sendText.Text = ConversionUtils.ConvertToHex(sendText.Text);
//                }
//                catch (Exception ex)
//                {
//                    MessageBox.Show($"转换为HEX失败: {ex.Message}");
//                    // 可以考虑在这里回退到ASCII模式
//                }
//            }
//        }

//        // ASCII模式选择事件
//        private void SendASCII_CheckedChanged(object sender, EventArgs e)
//        {
//            if (SendASCII.Checked && isConversionEnabled)
//            {
//                isSendingHex = false;
//                try
//                {
//                    // 使用工具类进行转换
//                    sendText.Text = ConversionUtils.ConvertToAscii(sendText.Text);
//                }
//                catch (Exception ex)
//                {
//                    MessageBox.Show($"转换为ASCII失败: {ex.Message}");
//                    // 可以考虑在这里回退到HEX模式
//                }
//            }
//        }
//        // 接收设置中的HEX模式切换
//        private void ReceiveHex_CheckedChanged(object sender, EventArgs e)
//        {
//            isReceivingHex = ReceiveHex.Checked;
//        }

//        // 接收设置中的ASCII模式切换
//        private void RecieveASCII_CheckedChanged(object sender, EventArgs e)
//        {
//            isReceivingHex = !RecieveASCII.Checked;
//        }

//        #endregion

//        #region 实现循环发送功能
//        // 循环发送定时器事件

//        private void LoopTimer_Tick(object sender, EventArgs e)
//        {
//            // 调用发送数据的方法
//            SendData();
//        }


//        // 停止循环发送
//        private void StopLoopSending()
//        {
//            if (isLoopSending)
//            {
//                loopTimer.Stop();
//                isLoopSending = false;
//                sendButton.Text = "发送"; // 恢复按钮文本
//            }
//        }



//        #endregion

//        #region data处理


//        // 发送数据的核心方法
//        private void SendData()
//        {
//            if (!serialPort1.IsOpen)
//            {
//                MessageBox.Show("请先打开串口！");
//                return;
//            }

//            string timestamp = DateTime.Now.ToString("[yyyy-MM-dd HH:mm:ss.fff]");
//            reciveText.AppendText(timestamp + "# 发送" + Environment.NewLine);

//            try
//            {
//                if (isSendingHex)
//                {
//                    string asciiText = ConversionUtils.ConvertToAscii(sendText.Text);
//                    byte[] buffer = Encoding.UTF8.GetBytes(asciiText);
//                    serialPort1.Write(buffer, 0, buffer.Length);

//                    reciveText.SelectionColor = Color.Green;
//                    reciveText.AppendText(sendText.Text + Environment.NewLine);
//                }
//                else
//                {
//                    serialPort1.Write(sendText.Text);
//                    reciveText.SelectionColor = Color.Green;
//                    reciveText.AppendText(sendText.Text + Environment.NewLine);
//                }
//            }
//            catch (FormatException)
//            {
//                MessageBox.Show("HEX格式错误！请确保输入有效的十六进制字符（0-9, A-F, a-f）且长度为偶数。");
//                StopLoopSending(); // 格式错误时停止循环
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"发送失败: {ex.Message}");
//                StopLoopSending(); // 发生错误时停止循环
//            }
//            finally
//            {
//                reciveText.SelectionColor = reciveText.ForeColor;
//                reciveText.ScrollToCaret();
//            }
//        }



//        // 处理接收到的数据
//        private void ProcessReceivedData()
//        {
//            try
//            {
//                // 获取当前时间戳
//                string timestamp = DateTime.Now.ToString("[yyyy-MM-dd HH:mm:ss.fff]");

//                // 读取串口数据
//                int bytesToRead = serialPort1.BytesToRead;
//                byte[] buffer = new byte[bytesToRead];
//                serialPort1.Read(buffer, 0, bytesToRead);

//                // 追加时间戳和接收标记
//                reciveText.AppendText(timestamp + "# 接收" + Environment.NewLine);

//                // 根据接收模式处理数据
//                if (isReceivingHex)
//                {
//                    // HEX模式：将字节数组转换为十六进制字符串
//                    reciveText.SelectionColor = Color.Blue;
//                    reciveText.AppendText(ConversionUtils.ConvertToHex(Encoding.UTF8.GetString(buffer)) + Environment.NewLine);
//                }
//                else
//                {
//                    // ASCII模式：直接显示文本
//                    reciveText.SelectionColor = Color.Blue;
//                    reciveText.AppendText(Encoding.UTF8.GetString(buffer) + Environment.NewLine);
//                }

//                // 重置文本颜色并滚动到最新内容
//                reciveText.SelectionColor = reciveText.ForeColor;
//                reciveText.ScrollToCaret();
//            }
//            catch (Exception ex)
//            {
//                // 简单的错误处理，可以根据需要扩展
//                Debug.WriteLine($"处理接收数据时出错: {ex.Message}");
//            }
//        }
//        #endregion
//    }
//}

