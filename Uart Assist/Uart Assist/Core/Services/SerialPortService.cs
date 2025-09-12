using System;
using System.IO.Ports;
using System.Text;
using Uart_Assist.Core.Models;

namespace Uart_Assist.Core.Services
{
    // 串口底层服务（无事件版本）
    internal class SerialPortService
    {
        private SerialPort _serialPort; // 底层串口实例
        private SerialPortConfig _config; // 当前配置

        // 串口是否打开
        public bool IsOpen => _serialPort != null && _serialPort.IsOpen;

        // 初始化串口（重新配置会释放旧实例）
        public void Initialize(SerialPortConfig config)
        {
            _config = config ?? throw new ArgumentNullException(nameof(config));
            if (_serialPort != null)
            {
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
        }

        // 打开串口
        public void Open()
        {
            if (_serialPort == null) throw new InvalidOperationException("串口未初始化");
            if (!_serialPort.IsOpen)
            {
                _serialPort.Open();
            }
        }

        // 关闭串口
        public void Close()
        {
            if (_serialPort != null && _serialPort.IsOpen)
            {
                _serialPort.Close();
            }
        }

        // 发送文本（按配置 Hex/ASCII）
        public void Send(string text)
        {
            if (_serialPort == null || !_serialPort.IsOpen)
                throw new InvalidOperationException("串口未打开");

            if (_config.IsHexMode)
            {
                byte[] buffer = HexStringToBytes(text);
                _serialPort.Write(buffer, 0, buffer.Length);
            }
            else
            {
                _serialPort.Write(text);
            }
        }

        // 发送字节
        public void Send(byte[] buffer)
        {
            if (_serialPort == null || !_serialPort.IsOpen)
                throw new InvalidOperationException("串口未打开");
            _serialPort.Write(buffer, 0, buffer.Length);
        }

        // 读取当前缓冲数据（无事件轮询方式）
        // 返回实际读取的字节数组；若无数据返回空数组。
        public byte[] ReadExisting()
        {
            if (_serialPort == null || !_serialPort.IsOpen) return Array.Empty<byte>();
            int count = _serialPort.BytesToRead;
            if (count <= 0) return Array.Empty<byte>();
            byte[] buffer = new byte[count];
            _serialPort.Read(buffer, 0, count);
            return buffer;
        }

        // HEX 字符串转字节数组（允许空格）
        private byte[] HexStringToBytes(string hex)
        {
            if (string.IsNullOrWhiteSpace(hex)) return Array.Empty<byte>();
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
    