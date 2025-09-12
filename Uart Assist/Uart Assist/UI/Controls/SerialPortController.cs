using System;
using System.IO.Ports;
using System.Windows.Forms;
using Uart_Assist.Core.Models;
using Uart_Assist.Core.Services;
using System.Timers; // 若已存在请忽略

namespace Uart_Assist.UI.Controls
{
    /// <summary>
    /// 串口控制器（无事件）：
    /// 聚合全部串口业务逻辑，UI 只负责：
    ///  - 采集参数调用 Configure / Open / Close
    ///  - 调用 Send / StartLoop / StopLoop
    ///  - 定时调用 ReadAvailable 获取数据
    ///  - 调用 ConvertText 进行发送框模式转换
    /// 不在控制器内做 UI 相关处理。
    /// </summary>
    internal class SerialPortController
    {
        private readonly SerialPortService _service;        // 底层服务（非事件）
        private SerialPortConfig _config;                   // 当前配置
        private System.Windows.Forms.Timer _loopTimer; // 假设使用 WinForms Timer，若已定义保持不变
        private string _loopPayload;
        private bool _loopHexMode; // 新增：记录循环发送是否 Hex

        /// <summary>
        /// 循环发送时每次实际发送后触发：参数(string rawText, bool isHexMode)
        /// rawText 为最初 StartLoop 传入的原始文本（可能是 HEX 字符串或 ASCII）
        /// </summary>
        public event Action<string, bool> LoopSent; // 新增事件

        /// <summary>
        /// 是否已打开
        /// </summary>
        public bool IsOpen => _service.IsOpen;

        /// <summary>
        /// 是否正在循环发送
        /// </summary>
        public bool IsLoopSending { get; private set; }

        /// <summary>
        /// 系统可用串口
        /// </summary>
        public string[] AvailablePorts => SerialPort.GetPortNames();

        public SerialPortController()
        {
            _service = new SerialPortService();
            _config = new SerialPortConfig();
            _loopTimer = new System.Windows.Forms.Timer();
            _loopTimer.Tick += (s, e) => LoopSendTick();
        }

        #region 配置 & 打开关闭
        /// <summary>
        /// 设置串口参数（不自动打开）
        /// </summary>
        public void Configure(string port, int baud, Parity parity, int dataBits, StopBits stopBits, Handshake handshake)
        {
            if (string.IsNullOrWhiteSpace(port)) throw new ArgumentException("端口无效", nameof(port));
            if (baud <= 0) throw new ArgumentException("波特率无效", nameof(baud));
            if (dataBits < 5 || dataBits > 8) throw new ArgumentException("数据位必须 5-8", nameof(dataBits));

            _config.PortName = port;
            _config.BaudRate = baud;
            _config.Parity = parity;
            _config.DataBits = dataBits;
            _config.StopBits = stopBits;
            _config.Handshake = handshake;
            _service.Initialize(_config);
        }

        /// <summary>
        /// 打开串口
        /// </summary>
        public void Open()
        {
            if (string.IsNullOrEmpty(_config.PortName)) throw new InvalidOperationException("未配置串口");
            _service.Open();
        }

        /// <summary>
        /// 关闭串口（自动停止循环发送）
        /// </summary>
        public void Close()
        {
            if (IsLoopSending) StopLoop();
            _service.Close();
        }
        #endregion

        #region 发送 / 循环发送
        /// <summary>
        /// 单次发送（根据 isHexMode 决定解析方式）
        /// UI 传入原始文本（可能带空格），控制器内部处理。
        /// </summary>
        public void Send(string text, bool isHexMode)
        {
            if (string.IsNullOrWhiteSpace(text)) return;
            _config.IsHexMode = isHexMode;
            if (isHexMode)
            {
                string compact = text.Replace(" ", "").ToUpper();
                ValidateHexString(compact);
                _service.Send(compact); // 底层按 HEX 解析
            }
            else
            {
                _service.Send(text);
            }
        }

        /// <summary>
        /// 启动循环发送
        /// </summary>
        public void StartLoop(string text, int intervalMs, bool isHexMode)
        {
            if (string.IsNullOrWhiteSpace(text)) throw new ArgumentException("发送内容为空", nameof(text));
            if (intervalMs <= 0) throw new ArgumentException("循环间隔必须 > 0", nameof(intervalMs));
            if (!IsOpen) throw new InvalidOperationException("串口未打开");
            if (IsLoopSending) return;

            _loopPayload = text;
            _loopHexMode = isHexMode; // 记录模式
            if (_loopTimer == null)
            {
                _loopTimer = new System.Windows.Forms.Timer();
                _loopTimer.Tick += (s, e) => LoopSendTick();
            }
            _loopTimer.Interval = intervalMs;
            IsLoopSending = true;
            // 立即发送一次
            Send(text, isHexMode);
            _loopTimer.Start();
        }

        /// <summary>
        /// 停止循环发送
        /// </summary>
        public void StopLoop()
        {
            if (!IsLoopSending) return;
            _loopTimer?.Stop();
            IsLoopSending = false;
        }

        /// <summary>
        /// 循环发送定时回调
        /// </summary>
        private void LoopSendTick()
        {
            if (!IsLoopSending || string.IsNullOrEmpty(_loopPayload)) return;
            try
            {
                // 复用已有发送逻辑，保证 HEX / ASCII 一致
                Send(_loopPayload, _loopHexMode);
                // 发送成功后触发事件
                LoopSent?.Invoke(_loopPayload, _loopHexMode);
            }
            catch
            {
                // 失败自动停止循环，防止持续异常；也可选择继续
                StopLoop();
                throw;
            }
        }
        #endregion

        #region 接收
        /// <summary>
        /// 读取当前缓冲区全部数据（无数据返回空数组）
        /// </summary>
        public byte[] ReadAvailable() => _service.ReadExisting();
        #endregion

        #region 文本模式转换
        /// <summary>
        /// 将发送框文本在 ASCII 与 HEX 之间转换。
        /// toHex = true : ASCII -> HEX
        /// toHex = false: HEX -> ASCII（允许带空格）
        /// </summary>
        public string ConvertText(string source, bool toHex)
        {
            if (string.IsNullOrEmpty(source)) return string.Empty;
            if (toHex)
            {
                // ASCII -> HEX 直接调用工具
                return ConversionUtils.ConvertToHex(source);
            }
            else
            {
                // HEX -> ASCII 兼容空格
                string compact = source.Replace(" ", "");
                return ConversionUtils.ConvertToAscii(compact);
            }
        }
        #endregion

        #region HEX 校验
        /// <summary>
        /// 校验 HEX 字符串（必须偶数长度且仅 0-9 A-F）
        /// </summary>
        private void ValidateHexString(string hex)
        {
            if (hex.Length % 2 != 0) throw new FormatException("HEX 长度必须为偶数");
            for (int i = 0; i < hex.Length; i++)
            {
                char c = hex[i];
                bool ok = (c >= '0' && c <= '9') || (c >= 'A' && c <= 'F');
                if (!ok) throw new FormatException("非法 HEX 字符: " + c);
            }
        }
        #endregion
    }
}
