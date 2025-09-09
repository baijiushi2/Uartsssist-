using System;
using Uart_Assist.Core.Model.SerialSettings;
using System.IO.Ports;
namespace Uart_Assist.Core.Services
{
    public class SerialPortService
    {
        private SerialPort _serialPort;

        public event EventHandler<byte[]> DataReceived;
        public event EventHandler<string> ErrorOccurred;
        public event EventHandler<bool> PortStateChanged;

        public bool IsOpen => _serialPort?.IsOpen ?? false;

        public void Initialize(SerialPortSettings settings)
        {
            _serialPort = new SerialPort(
                settings.PortName,
                settings.BaudRate,
                settings.Parity,
                settings.DataBits,
                settings.StopBits)
            {
                Handshake = settings.Handshake
            };
            _serialPort.DataReceived += OnDataReceived;
        }

        public void Open()
        {
            try
            {
                _serialPort.Open();
                PortStateChanged?.Invoke(this, true);
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke(this, ex.Message);
                throw; // 让调用方也能捕获
            }
        }

        public void Close()
        {
            try
            {
                _serialPort.Close();
                PortStateChanged?.Invoke(this, false);
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke(this, ex.Message);
                throw; // 让调用方也能捕获
            }
        }

        public void Send(string text)
        {
            try
            {
                _serialPort.Write(text);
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
            int count = _serialPort.BytesToRead;
            byte[] buffer = new byte[count];
            _serialPort.Read(buffer, 0, count);
            DataReceived?.Invoke(this, buffer);
        }
    }
}
