using System;
using System.Text;

public static class ConversionUtils
{
    /// <summary>
    /// 将ASCII文本转换为十六进制格式字符串
    /// </summary>
    /// <param name="asciiText">要转换的ASCII文本</param>
    /// <returns>十六进制格式字符串（每两个字符以空格分隔）</returns>
    public static string ConvertToHex(string asciiText)
    {
        if (string.IsNullOrEmpty(asciiText))
            return string.Empty;

        try
        {
            byte[] data = Encoding.UTF8.GetBytes(asciiText);
            StringBuilder hexBuilder = new StringBuilder();

            for (int i = 0; i < data.Length; i++)
            {
                hexBuilder.Append(data[i].ToString("X2")); // 转换为两位十六进制
                if (i < data.Length - 1)
                    hexBuilder.Append(" "); // 添加空格分隔
            }

            return hexBuilder.ToString();
        }
        catch (Exception ex)
        {
            // 在实际项目中，可以考虑记录日志而不是直接抛出异常
            throw new InvalidOperationException("转换为HEX失败", ex);
        }
    }

    /// <summary>
    /// 将十六进制格式字符串转换为ASCII文本
    /// </summary>
    /// <param name="hexText">要转换的十六进制字符串（可包含空格）</param>
    /// <returns>ASCII文本</returns>
    public static string ConvertToAscii(string hexText)
    {
        if (string.IsNullOrEmpty(hexText))
            return string.Empty;

        try
        {
            // 移除所有空格
            string hexString = hexText.Replace(" ", "");

            // 确保十六进制字符串长度为偶数
            if (hexString.Length % 2 != 0)
            {
                throw new ArgumentException("HEX数据长度必须为偶数");
            }

            byte[] bytes = new byte[hexString.Length / 2];
            for (int i = 0; i < bytes.Length; i++)
            {
                string hexByte = hexString.Substring(i * 2, 2);
                bytes[i] = Convert.ToByte(hexByte, 16); // 将十六进制转换为字节
            }

            return Encoding.UTF8.GetString(bytes);
        }
        catch (FormatException)
        {
            throw new ArgumentException("包含无效的HEX字符！只能包含0-9, A-F, a-f和空格。");
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("转换为ASCII失败", ex);
        }
    }
}