using System;
using System.IO.Ports;
using System.Text;
using Uart_Assist.Core.Models;

namespace Uart_Assist.Core.Services
{
    internal class SerialPortService
    {
        private SerialPort _serialPort;
        private SerialPortConfig _config;

        // 事件：数据接收、错误、串口状态变更
        public event EventHandler<byte[]> DataReceived;
        public event EventHandler<string> ErrorOccurred;
        public event EventHandler<bool> PortStateChanged;

        public bool IsOpen => _serialPort != null && _serialPort.IsOpen;

        public void Initialize(SerialPortConfig config)
        {
            _config = config ?? throw new ArgumentNullException(nameof(config));
            if (_serialPort != null)
            {
                _serialPort.DataReceived -= OnDataReceived;
                if (_serialPort.IsOpen) _serialPort.Close();
                _serialPort.Dispose();
            }

            _serialPort = new SerialPort(
                config.PortName,
                config.BaudRate,
                config.Parity,
                config.DataBits,
                config.StopBits)
            {
                Handshake = config.Handshake,
                Encoding = Encoding.UTF8
            };
            _serialPort.DataReceived += OnDataReceived;
        }

        public void Open()
        {
            try
            {
                if (_serialPort == null) throw new InvalidOperationException("串口未初始化");
                if (!_serialPort.IsOpen)
                {
                    _serialPort.Open();
                    PortStateChanged?.Invoke(this, true);
                }
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke(this, ex.Message);
                throw;
            }
        }

        public void Close()
        {
            try
            {
                if (_serialPort != null && _serialPort.IsOpen)
                {
                    _serialPort.Close();
                    PortStateChanged?.Invoke(this, false);
                }
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke(this, ex.Message);
                throw;
            }
        }

        public void Send(string text)
        {
            try
            {
                if (_serialPort == null || !_serialPort.IsOpen)
                    throw new InvalidOperationException("串口未打开");
                if (_config.IsHexMode)
                {
                    // 假设 text 是 HEX 字符串（如 "A0 01 FF"），需要转为字节
                    byte[] buffer = HexStringToBytes(text);
                    _serialPort.Write(buffer, 0, buffer.Length);
                }
                else
                {
                    _serialPort.Write(text);
                }
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke(this, ex.Message);
                throw;
            }
        }

        public void Send(byte[] buffer)
        {
            try
            {
                if (_serialPort == null || !_serialPort.IsOpen)
                    throw new InvalidOperationException("串口未打开");
                _serialPort.Write(buffer, 0, buffer.Length);
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke(this, ex.Message);
                throw;
            }
        }

        private void OnDataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                int count = _serialPort.BytesToRead;
                byte[] buffer = new byte[count];
                _serialPort.Read(buffer, 0, count);
                DataReceived?.Invoke(this, buffer);
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke(this, ex.Message);
            }
        }

        // HEX字符串转字节数组（支持空格分隔）
        private byte[] HexStringToBytes(string hex)
        {
            hex = hex.Replace(" ", "");
            if (hex.Length % 2 != 0)
                throw new FormatException("HEX字符串长度必须为偶数");
            byte[] bytes = new byte[hex.Length / 2];
            for (int i = 0; i < bytes.Length; i++)
            {
                bytes[i] = Convert.ToByte(hex.Substring(i * 2, 2), 16);
            }
            return bytes;
        }
    }
}
