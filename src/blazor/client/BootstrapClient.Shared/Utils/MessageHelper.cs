// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using System.Data;
using System.Text;

namespace BootstrapClient.Web.Shared.Utils;

/// <summary>
/// 
/// </summary>
public static class MessageHelper
{
    /// <summary>
    /// 将 16 进制空格分隔字符串转化为数组
    /// </summary>
    /// <param name="hexString"></param>
    /// <returns></returns>
    public static byte[] ConvertFromHexString(string hexString) => hexString.Split(' ').Select(v => Convert.ToByte(v, 16)).ToArray();

    /// <summary>
    /// 将 byte[] 转化为 16进制空格分隔的字符串
    /// </summary>
    /// <param name="bytes"></param>
    /// <returns></returns>
    public static string ConvertToHexString(byte[] bytes) => string.Join(" ", bytes.Select(i => i.ToString("X2")));

    /// <summary>
    /// 将 16 进制不带空格字符串转化为数组
    /// </summary>
    /// <param name="originalString"></param>
    /// <returns></returns>
    public static byte[] ConvertFromString(string originalString)
    {
        var ret = new List<byte>();
        while (originalString.Length > 0)
        {
            var seg = originalString[..2];
            originalString = originalString[2..];
            ret.Add(Convert.ToByte(seg, 16));
        }
        return [.. ret];
    }

    /// <summary>
    /// 将 byte[] 转化为 16 进制字符串
    /// </summary>
    /// <param name="bytes"></param>
    /// <returns></returns>
    public static string ConvertToString(byte[] bytes) => string.Join("", bytes.Select(i => i.ToString("X2")));

    /// <summary>
    /// 将字符串转化为 byte[]
    /// </summary>
    /// <param name="data"></param>
    /// <returns></returns>
    public static byte[] GetBytes(string data) => Encoding.ASCII.GetBytes(data);

    /// <summary>
    /// 将 byte[] 转化为 string
    /// </summary>
    /// <param name="buffer"></param>
    /// <returns></returns>
    public static string GetString(byte[] buffer) => Encoding.ASCII.GetString(buffer);

    /// <summary>
    /// 将 byte[] 转化为 string
    /// </summary>
    /// <param name="buffer"></param>
    /// <returns></returns>
    public static string GetString(IEnumerable<byte> buffer) => Encoding.ASCII.GetString(buffer.ToArray());

    /// <summary>
    /// 
    /// </summary>
    /// <param name="hexString"></param>
    /// <param name="splitLength"></param>
    /// <returns></returns>
    public static List<string> SplitHexString(string hexString, int splitLength)
    {
        List<string> hexDigits = new List<string>();

        for (int i = 0; i < hexString.Length; i += splitLength)
        {
            int length = Math.Min(splitLength, hexString.Length - i);
            string hexDigit = hexString.Substring(i, length);
            hexDigits.Add(hexDigit);
        }

        return hexDigits;
    }

    /// <summary>
    /// 将16 进制字节数组转化成2进制字符串
    /// </summary>
    /// <param name="bytes"></param>
    /// <returns></returns>
    public static string ConvertToBinString(byte[] bytes) => string.Join("", bytes.Select(i => Convert.ToString(i, 2).PadLeft(8, '0')));

    /// <summary>
    /// CRC16 TITT False 算法
    /// </summary>
    /// <param name="data"></param>
    /// <param name="datalen"></param>
    /// <returns></returns>
    public static ushort CRC16(byte[] data, int datalen)
    {
        ushort wCRCin = 0xFFFF;
        ushort wCPoly = 0x1021;
        uint j = 0;

        while ((datalen--) > 0)
        {
            wCRCin ^= (ushort)(data[j++] << 8);
            for (int i = 0; i < 8; i++)
            {
                if ((wCRCin & 0x8000) != 0)
                    wCRCin = (ushort)((wCRCin << 1) ^ wCPoly);
                else
                    wCRCin = (ushort)(wCRCin << 1);
            }
        }
        return (wCRCin);
    }
}
