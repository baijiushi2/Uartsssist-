using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace 串口助手
{
    public delegate void TransmitData(byte[] data);

    public class TransmitEventAgrs:EventArgs
    {

    }
}
