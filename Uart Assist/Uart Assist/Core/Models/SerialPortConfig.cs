using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Uart_Assist.Core.Models
{
    internal class SerialPortConfig
    {

        //串口配置 串口名 波特率 校验位 数据位 停止位 流控制
        public string PortName { get; set; }
        public int BaudRate { get; set; }
        public Parity Parity { get; set; }
        public int DataBits { get; set; }
        public StopBits StopBits { get; set; }
        public Handshake Handshake { get; set; }

        // 常用收发设置
        public bool IsHexMode { get; set; } // 统一收发模式
        public bool IsSend { get; set; }    // 发送状态
        public bool LoopSendEnabled { get; set; } // 循环发送
        public int LoopInterval { get; set; }   // 循环发送间隔（毫秒）

    }

}