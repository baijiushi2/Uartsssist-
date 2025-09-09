using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Uart_Assist.Core.Services
{
    public class TransmissionConfig
    {
            public bool IsHexMode { get; set; }
            public bool ShowTimestamps { get; set; } = true;
            public bool AutoWrap { get; set; }
            public bool LoopEnabled { get; set; }
            public int LoopInterval { get; set; } = 1000;
    }
}
