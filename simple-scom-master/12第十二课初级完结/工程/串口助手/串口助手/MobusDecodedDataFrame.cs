using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace 串口助手
{
    public class MobusDecodedDataFrame : DecodedData
    {
        public override byte[] decodeDataFrame(Queue<byte> buffer)
        {
            // modbus 的实现
            // code....
            //throw new NotImplementedException();
            return null;
        }
    }
}
